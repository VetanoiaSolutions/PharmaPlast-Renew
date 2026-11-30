using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Infrastructure.Persistence;

namespace Pharmaplast.WpImporter
{
    /// <summary>
    /// Loads backend/seed/translations/&lt;lang&gt;.json (keys = exact English text) into the database:
    ///  - Arabic fills the Ar* columns, only where they are still empty (never overwrites an editor's Arabic);
    ///  - other languages replace their rows in the Translations table.
    /// Matching is by English text, so it survives re-imports (ids change, text does not).
    /// </summary>
    public static class TranslationSeeder
    {
        private record LangFile(Dictionary<string, string> Categories, Dictionary<string, ProductText> Products, Dictionary<string, string> Content);
        private record ProductText(string? Name, string? ShortDescription);

        public static async Task<string> ApplyAsync(AppDbContext db, string directory)
        {
            var files = Directory.GetFiles(directory, "*.json").Where(f => Path.GetFileNameWithoutExtension(f) != "source").OrderBy(f => f).ToList();
            var categories = await db.Categories.ToListAsync();
            var products = await db.Products.ToListAsync();
            var content = await db.ContentItems.Where(i => i.Section.StartsWith("home.") || i.Section.StartsWith("site.") || i.Section == "contact.details").ToListAsync();
            var report = new List<string>();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            foreach (var file in files)
            {
                var lang = Path.GetFileNameWithoutExtension(file);
                if (!Languages.All.Contains(lang) || lang == Languages.English) { report.Add($"{lang}: skipped (not a site language)"); continue; }
                var data = JsonSerializer.Deserialize<LangFile>(await File.ReadAllTextAsync(file), options)
                           ?? throw new InvalidDataException($"{file} is empty");
                var cats = Normalize(data.Categories);
                var content2 = Normalize(data.Content);
                var prods = (data.Products ?? new()).ToDictionary(p => p.Key.Trim(), p => p.Value);
                var rows = new List<Translation>();
                var arabic = lang == Languages.Arabic;

                void Add(string type, int id, string field, string? value)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        rows.Add(new Translation { EntityType = type, EntityId = id, Field = field, Lang = lang, Value = value.Trim(), ModifiedDate = DateTime.UtcNow });
                }
                string? T(Dictionary<string, string> map, string? english) => english != null && map.TryGetValue(english.Trim(), out var v) ? v : null;

                foreach (var c in categories)
                {
                    var name = T(cats, c.Name);
                    if (arabic) { if (string.IsNullOrWhiteSpace(c.ArName) && name != null) c.ArName = name; }
                    else Add(TranslatableTypes.Category, c.Id, TranslatableFields.Name, name);
                }

                foreach (var p in products)
                {
                    if (!prods.TryGetValue(p.Name.Trim(), out var text)) continue;
                    if (arabic)
                    {
                        if (string.IsNullOrWhiteSpace(p.ArName)) p.ArName = text.Name;
                        if (string.IsNullOrWhiteSpace(p.ArShortDescription) && p.ShortDescription != null) p.ArShortDescription = text.ShortDescription;
                    }
                    else
                    {
                        Add(TranslatableTypes.Product, p.Id, TranslatableFields.Name, text.Name);
                        if (p.ShortDescription != null) Add(TranslatableTypes.Product, p.Id, TranslatableFields.ShortDescription, text.ShortDescription);
                    }
                }

                foreach (var i in content)
                {
                    // Contact details hold one value per line (addresses): translate line by line.
                    string? body;
                    if (i.Section == "contact.details" && i.Body != null)
                    {
                        var original = i.Body.Split('\n').Select(l => l.Trim()).ToList();
                        var translated = original.Select(l => T(content2, l) ?? l).ToList();
                        body = translated.SequenceEqual(original) ? null : string.Join("\n", translated);
                    }
                    else body = T(content2, i.Body);
                    var (title, subtitle, link) = (T(content2, i.Title), T(content2, i.Subtitle), T(content2, i.LinkText));
                    if (arabic)
                    {
                        if (string.IsNullOrWhiteSpace(i.ArTitle) && title != null) i.ArTitle = title;
                        if (string.IsNullOrWhiteSpace(i.ArSubtitle) && subtitle != null) i.ArSubtitle = subtitle;
                        if (string.IsNullOrWhiteSpace(i.ArBody) && body != null) i.ArBody = body;
                        if (string.IsNullOrWhiteSpace(i.ArLinkText) && link != null) i.ArLinkText = link;
                    }
                    else
                    {
                        Add(TranslatableTypes.ContentItem, i.Id, TranslatableFields.Title, title);
                        Add(TranslatableTypes.ContentItem, i.Id, TranslatableFields.Subtitle, subtitle);
                        Add(TranslatableTypes.ContentItem, i.Id, TranslatableFields.Body, body);
                        Add(TranslatableTypes.ContentItem, i.Id, TranslatableFields.LinkText, link);
                    }
                }

                if (!arabic)
                {
                    await db.Translations.Where(t => t.Lang == lang).ExecuteDeleteAsync();
                    db.Translations.AddRange(rows);
                }
                await db.SaveChangesAsync();
                report.Add(arabic ? $"{lang}: Arabic columns filled where empty" : $"{lang}: {rows.Count} translated fields");
            }
            return string.Join(Environment.NewLine, report);
        }

        private static Dictionary<string, string> Normalize(Dictionary<string, string>? map)
            => (map ?? new()).GroupBy(p => p.Key.Trim()).ToDictionary(g => g.Key, g => g.First().Value);
    }
}
