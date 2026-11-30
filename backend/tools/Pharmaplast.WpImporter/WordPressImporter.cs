using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Domain.Entities.CatalogEntities;
using Pharmaplast.Domain.Entities.MediaEntities;
using Pharmaplast.Infrastructure.Persistence;

namespace Pharmaplast.WpImporter
{
    /// <summary>
    /// Reads the WordPress catalogue (products, product categories, their images, ACF product-info fields) and writes it
    /// into the new schema. Only images actually used by a product or category (plus files linked from their text) are copied,
    /// keeping their WordPress path ("2025/06/x.png") so links inside the text keep working under /uploads/.
    /// </summary>
    public partial class WordPressImporter(ImportOptions o, AppDbContext db)
    {
        private static readonly HashSet<string> ImageMimeTypes = new(StringComparer.OrdinalIgnoreCase) { "image/jpeg", "image/png", "image/gif", "image/webp" };
        private static readonly string[] ThumbSizePreference = { "medium_large", "medium", "woocommerce_single" };

        private readonly List<string> _warnings = new();
        private int _filesCopied, _filesAlreadyThere, _filesFromFallback;

        private string T(string table) => o.Prefix + table;   // prefix is validated in ImportOptions

        public async Task<int> RunAsync()
        {
            if (!Directory.Exists(o.UploadsSource))
            {
                Console.Error.WriteLine($"Uploads source folder not found: {o.UploadsSource}");
                return 1;
            }

            if (await db.Products.AnyAsync() || await db.Categories.AnyAsync() || await db.MediaFiles.AnyAsync() || await db.ContentItems.AnyAsync() || await db.Posts.AnyAsync())
            {
                if (!o.Reset)
                {
                    Console.Error.WriteLine("The target database already holds catalogue data. Re-run with --reset to delete it and import again.");
                    return 1;
                }
                Console.WriteLine("--reset: deleting existing products, categories, media rows, page content and posts (quote requests and messages are kept)...");
                await ResetCatalogueAsync();
            }

            await using var wp = new NpgsqlConnection(o.WordPressConnection);
            await wp.OpenAsync();

            Console.WriteLine("Reading WordPress data...");
            var categories = await ReadCategoriesAsync(wp);
            var products = await ReadProductsAsync(wp);
            var meta = await ReadProductMetaAsync(wp, products.Select(p => p.Id).ToArray());
            var links = await ReadProductCategoryLinksAsync(wp);
            Console.WriteLine($"  {products.Count} products, {categories.Count} categories");

            // Every attachment we need: product main image + gallery, category image.
            var attachmentIds = new HashSet<long>();
            foreach (var p in products)
            {
                if (long.TryParse(Meta(meta, p.Id, "_thumbnail_id"), out var thumb)) attachmentIds.Add(thumb);
                attachmentIds.UnionWith(GalleryIds(Meta(meta, p.Id, "_product_image_gallery")));
            }
            foreach (var c in categories.Where(c => c.ThumbnailId > 0)) attachmentIds.Add(c.ThumbnailId);

            var attachments = await ReadAttachmentsAsync(wp, attachmentIds.ToArray());
            Console.WriteLine($"  {attachments.Count} images referenced by products and categories");

            await using var tx = await db.Database.BeginTransactionAsync();

            // 1. Media
            Console.WriteLine("Copying images and creating the media library...");
            var mediaByWpId = new Dictionary<long, MediaFile>();
            foreach (var a in attachments)
            {
                var media = CopyAttachment(a);
                if (media != null) mediaByWpId[a.Id] = media;
            }
            db.MediaFiles.AddRange(mediaByWpId.Values);
            await db.SaveChangesAsync();

            // 2. Categories (parents linked in a second pass, once every row has its new Id)
            var referencedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var usedCategorySlugs = new HashSet<string>();
            var categoryByWpId = new Dictionary<long, Category>();
            foreach (var c in categories)
            {
                var entity = new Category
                {
                    Name = WebUtility.HtmlDecode(c.Name).Trim(),
                    Slug = UniqueSlug(c.Slug, c.Name, usedCategorySlugs),
                    Description = NullIfEmpty(ContentCleaner.PlainText(c.Description)),
                    SortOrder = c.Order,
                    ImageId = mediaByWpId.GetValueOrDefault(c.ThumbnailId)?.Id,
                    IsActive = c.Slug != "uncategorized",
                    LegacyWpId = c.Id,
                    CreationDate = DateTime.UtcNow
                };
                categoryByWpId[c.Id] = entity;
            }
            db.Categories.AddRange(categoryByWpId.Values);
            await db.SaveChangesAsync();
            foreach (var c in categories.Where(c => c.ParentId > 0))
            {
                if (categoryByWpId.TryGetValue(c.ParentId, out var parent)) categoryByWpId[c.Id].ParentId = parent.Id;
                else _warnings.Add($"Category '{c.Name}' points to missing parent term {c.ParentId}; imported as a top-level category.");
            }
            await db.SaveChangesAsync();

            // 3. Products
            Console.WriteLine("Importing products...");
            var categoriesOf = links.ToLookup(l => l.ProductId, l => l.TermId);
            var usedProductSlugs = new HashSet<string>();
            var imported = new List<Product>();
            int sectionCount = 0, withoutImage = 0, withoutCategory = 0;

            foreach (var p in products)
            {
                var name = WebUtility.HtmlDecode(p.Title).Trim();
                if (name.Length == 0) { _warnings.Add($"Product {p.Id} has no title; skipped."); continue; }

                var product = new Product
                {
                    Name = Truncate(name, 250),
                    Slug = UniqueSlug(p.Slug, name, usedProductSlugs),
                    Sku = NullIfEmpty(Meta(meta, p.Id, "_sku")?.Trim()),
                    IsActive = p.Status == "publish",
                    IsNew = Meta(meta, p.Id, "qodef_show_new_sign") == "yes",
                    SortOrder = p.MenuOrder,
                    LegacyWpId = p.Id,
                    CreationDate = p.CreatedUtc ?? DateTime.UtcNow,
                    ModifiedDate = p.ModifiedUtc
                };

                if (long.TryParse(Meta(meta, p.Id, "_thumbnail_id"), out var thumbId) && mediaByWpId.TryGetValue(thumbId, out var main))
                    product.MainImageId = main.Id;
                else withoutImage++;

                var order = 0;
                foreach (var galleryId in GalleryIds(Meta(meta, p.Id, "_product_image_gallery")).Distinct())
                    if (mediaByWpId.TryGetValue(galleryId, out var img) && img.Id != product.MainImageId)
                        product.Images.Add(new ProductImage { MediaFileId = img.Id, SortOrder = order++, CreationDate = DateTime.UtcNow });

                foreach (var termId in categoriesOf[p.Id].Distinct())
                    if (categoryByWpId.TryGetValue(termId, out var cat))
                        product.ProductCategories.Add(new ProductCategory { CategoryId = cat.Id });
                if (product.ProductCategories.Count == 0) withoutCategory++;

                var sectionOrder = 0;
                foreach (var def in SectionMap.All)
                {
                    var content = def.MetaKeys
                        .Select(k => ContentCleaner.Clean(Meta(meta, p.Id, k), referencedFiles))
                        .FirstOrDefault(c => c.Length > 0);
                    if (content == null) continue;
                    product.InfoSections.Add(new ProductInfoSection
                    {
                        Key = def.Key, Title = def.Title, ArTitle = def.ArTitle, Content = content,
                        SortOrder = sectionOrder++, CreationDate = DateTime.UtcNow
                    });
                }
                sectionCount += product.InfoSections.Count;

                // Card text: the WooCommerce short description, else the start of the description section.
                var shortText = ContentCleaner.PlainText(p.Excerpt);
                if (shortText.Length == 0)
                    shortText = ContentCleaner.PlainText(product.InfoSections.FirstOrDefault(s => s.Key == "description")?.Content);
                product.ShortDescription = NullIfEmpty(Summarize(shortText, 220));

                imported.Add(product);
            }
            db.Products.AddRange(imported);
            await db.SaveChangesAsync();

            // 4. Page content (Home, About, Careers, Contact) and blog/event posts
            Console.WriteLine("Importing page content and posts...");
            var (contentItems, postCount) = await ImportSiteContentAsync(wp, mediaByWpId, referencedFiles);
            var (menuOrdered, menuIcons) = await ApplyCategoryMenuAsync(wp, categoryByWpId);
            await tx.CommitAsync();

            // 5. Files linked from product and post text (images, PDFs) — copied with the same path so the links work.
            var missingLinked = 0;
            foreach (var path in referencedFiles)
                if (!CopyFile(path)) missingLinked++;

            // Report
            var report = new StringBuilder();
            report.AppendLine($"Import finished {DateTime.UtcNow:u}");
            report.AppendLine($"Products:   {imported.Count} ({imported.Count(p => p.IsActive)} visible, {imported.Count(p => !p.IsActive)} hidden drafts/private)");
            report.AppendLine($"            {imported.Count(p => p.IsNew)} marked New, {withoutImage} without a main image, {withoutCategory} without a category");
            report.AppendLine($"Sections:   {sectionCount}");
            report.AppendLine($"Categories: {categoryByWpId.Count}");
            report.AppendLine($"Category menu: {menuOrdered} categories ordered like the old menu, {menuIcons} icons");
            report.AppendLine($"Content:    {contentItems} page section items, {postCount} posts");
            report.AppendLine($"Media:      {db.MediaFiles.Local.Count} images ({_filesCopied} files copied, {_filesAlreadyThere} already present, {_filesFromFallback} taken from the fallback folder)");
            report.AppendLine($"Linked files in product text: {referencedFiles.Count} ({missingLinked} missing in the source folder)");
            if (_warnings.Count > 0)
            {
                report.AppendLine().AppendLine($"Warnings ({_warnings.Count}):");
                foreach (var w in _warnings) report.AppendLine("  - " + w);
            }

            var reportPath = Path.Combine(Path.GetDirectoryName(o.UploadsTarget.TrimEnd('\\', '/'))!, "import-report.txt");
            await File.WriteAllTextAsync(reportPath, report.ToString());
            Console.WriteLine();
            Console.WriteLine(string.Join(Environment.NewLine, report.ToString().Split(Environment.NewLine).Take(10)));
            Console.WriteLine($"Full report: {reportPath}");
            return 0;
        }

        // ── Files ──────────────────────────────────────────────────────────────────

        private MediaFile? CopyAttachment(WpAttachment a)
        {
            if (string.IsNullOrEmpty(a.File)) { _warnings.Add($"Attachment {a.Id} has no file path; skipped."); return null; }
            if (!ImageMimeTypes.Contains(a.MimeType)) { _warnings.Add($"Attachment {a.Id} ({a.File}) is {a.MimeType}, not a supported image; skipped."); return null; }
            if (!CopyFile(a.File)) return null;

            var source = SafeJoin(o.UploadsTarget, a.File)!;   // just copied there (from the source or the fallback folder)
            var media = new MediaFile
            {
                FileName = Truncate(Path.GetFileName(a.File), 255),
                StoragePath = a.File.Replace('\\', '/'),
                ContentType = a.MimeType,
                SizeBytes = new FileInfo(source).Length,
                Width = PhpInt(a.Metadata, "width"),
                Height = PhpInt(a.Metadata, "height"),
                AltText = NullIfEmpty(Truncate(WebUtility.HtmlDecode(a.Alt ?? "").Trim(), 300)),
                LegacyWpId = a.Id,
                CreationDate = DateTime.UtcNow
            };

            // A smaller copy WordPress already generated, used for cards and lists.
            var dir = Path.GetDirectoryName(a.File)?.Replace('\\', '/');
            foreach (var size in ThumbSizePreference)
            {
                var thumbFile = PhpSizeFile(a.Metadata, size);
                if (thumbFile == null) continue;
                var thumbPath = string.IsNullOrEmpty(dir) ? thumbFile : $"{dir}/{thumbFile}";
                if (CopyFile(thumbPath, warnIfMissing: false)) { media.ThumbPath = thumbPath; break; }
            }
            return media;
        }

        /// <summary>Copies uploads-relative path from source to target. False (with a warning) when the source file is missing.</summary>
        private bool CopyFile(string relativePath, bool warnIfMissing = true)
        {
            var source = SafeJoin(o.UploadsSource, relativePath);
            var target = SafeJoin(o.UploadsTarget, relativePath);
            if (source == null || target == null) { _warnings.Add($"Unsafe path ignored: {relativePath}"); return false; }
            if (!File.Exists(source) && o.UploadsFallback != null)
            {
                // Files added to the live site after the local copy was taken, downloaded separately.
                var fallback = SafeJoin(o.UploadsFallback, relativePath);
                if (fallback != null && File.Exists(fallback)) { source = fallback; _filesFromFallback++; }
            }
            if (!File.Exists(source))
            {
                if (warnIfMissing) _warnings.Add($"File missing in the WordPress uploads folder: {relativePath}");
                return false;
            }

            var sourceInfo = new FileInfo(source);
            if (File.Exists(target) && new FileInfo(target).Length == sourceInfo.Length) { _filesAlreadyThere++; return true; }

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, overwrite: true);
            _filesCopied++;
            return true;
        }

        /// <summary>Joins root + relative path; null if the result would leave root ("../").</summary>
        private static string? SafeJoin(string root, string relativePath)
        {
            var full = Path.GetFullPath(Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
            return full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) ? full : null;
        }

        // ── Reset ──────────────────────────────────────────────────────────────────

        private async Task ResetCatalogueAsync()
        {
            await db.Translations.ExecuteDeleteAsync();   // ids change on re-import; the seeder recreates them by English text
            await db.ContentItems.ExecuteDeleteAsync();
            await db.Posts.ExecuteDeleteAsync();
            await db.ProductInfoSections.ExecuteDeleteAsync();
            await db.ProductImages.ExecuteDeleteAsync();
            await db.ProductCategories.ExecuteDeleteAsync();
            await db.QuoteRequestItems.ExecuteUpdateAsync(s => s.SetProperty(i => i.ProductId, (int?)null));
            await db.Products.ExecuteDeleteAsync();
            await db.Categories.ExecuteUpdateAsync(s => s.SetProperty(c => c.ParentId, (int?)null));
            await db.Categories.ExecuteDeleteAsync();
            await db.MediaFiles.ExecuteDeleteAsync();
        }

        // ── WordPress reads ────────────────────────────────────────────────────────

        private record WpCategory(long Id, string Name, string Slug, long ParentId, string? Description, long ThumbnailId, int Order);
        private record WpProduct(long Id, string Title, string Slug, string? Excerpt, string Status, int MenuOrder, DateTime? CreatedUtc, DateTime? ModifiedUtc);
        private record WpLink(long ProductId, long TermId);
        private record WpAttachment(long Id, string MimeType, string? File, string? Metadata, string? Alt);

        private async Task<List<WpCategory>> ReadCategoriesAsync(NpgsqlConnection wp)
        {
            var sql = $"""
                select t.term_id, t.name, t.slug, tt.parent, tt.description,
                       (select m.meta_value from {T("termmeta")} m where m.term_id = t.term_id and m.meta_key = 'thumbnail_id' limit 1),
                       (select m.meta_value from {T("termmeta")} m where m.term_id = t.term_id and m.meta_key = 'order' limit 1)
                from {T("terms")} t join {T("term_taxonomy")} tt on tt.term_id = t.term_id
                where tt.taxonomy = 'product_cat'
                order by t.term_id
                """;
            var list = new List<WpCategory>();
            await using var cmd = new NpgsqlCommand(sql, wp);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                list.Add(new WpCategory(Convert.ToInt64(r[0]), r.GetString(1), r.GetString(2), Convert.ToInt64(r[3]),
                    r.IsDBNull(4) ? null : r.GetString(4),
                    long.TryParse(r.IsDBNull(5) ? null : r.GetString(5), out var thumb) ? thumb : 0,
                    int.TryParse(r.IsDBNull(6) ? null : r.GetString(6), out var ord) ? ord : 0));
            return list;
        }

        private async Task<List<WpProduct>> ReadProductsAsync(NpgsqlConnection wp)
        {
            var sql = $"""
                select "ID", post_title, post_name, post_excerpt, post_status, menu_order, post_date_gmt, post_modified_gmt
                from {T("posts")}
                where post_type = 'product' and post_status in ('publish', 'private', 'draft')
                order by "ID"
                """;
            var list = new List<WpProduct>();
            await using var cmd = new NpgsqlCommand(sql, wp);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                list.Add(new WpProduct(Convert.ToInt64(r[0]), r.GetString(1), r.IsDBNull(2) ? "" : r.GetString(2),
                    r.IsDBNull(3) ? null : r.GetString(3), r.GetString(4), Convert.ToInt32(r[5]), Utc(r, 6), Utc(r, 7)));
            return list;
        }

        private async Task<Dictionary<(long, string), string>> ReadProductMetaAsync(NpgsqlConnection wp, long[] productIds)
        {
            var keys = SectionMap.AllMetaKeys.Concat(new[] { "_sku", "_thumbnail_id", "_product_image_gallery", "qodef_show_new_sign" }).ToArray();
            var sql = $"select post_id, meta_key, meta_value from {T("postmeta")} where post_id = any(@ids) and meta_key = any(@keys) order by meta_id";
            var result = new Dictionary<(long, string), string>();
            await using var cmd = new NpgsqlCommand(sql, wp);
            cmd.Parameters.AddWithValue("ids", productIds);
            cmd.Parameters.AddWithValue("keys", keys);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                if (!r.IsDBNull(2)) result[(Convert.ToInt64(r[0]), r.GetString(1))] = r.GetString(2);   // last row wins, like get_post_meta
            return result;
        }

        private async Task<List<WpLink>> ReadProductCategoryLinksAsync(NpgsqlConnection wp)
        {
            var sql = $"""
                select tr.object_id, tt.term_id
                from {T("term_relationships")} tr join {T("term_taxonomy")} tt on tt.term_taxonomy_id = tr.term_taxonomy_id
                where tt.taxonomy = 'product_cat'
                """;
            var list = new List<WpLink>();
            await using var cmd = new NpgsqlCommand(sql, wp);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync()) list.Add(new WpLink(Convert.ToInt64(r[0]), Convert.ToInt64(r[1])));
            return list;
        }

        private async Task<List<WpAttachment>> ReadAttachmentsAsync(NpgsqlConnection wp, long[] ids)
        {
            var sql = $"""
                select p."ID", p.post_mime_type,
                       max(case when m.meta_key = '_wp_attached_file' then m.meta_value end),
                       max(case when m.meta_key = '_wp_attachment_metadata' then m.meta_value end),
                       max(case when m.meta_key = '_wp_attachment_image_alt' then m.meta_value end)
                from {T("posts")} p
                left join {T("postmeta")} m on m.post_id = p."ID"
                     and m.meta_key in ('_wp_attached_file', '_wp_attachment_metadata', '_wp_attachment_image_alt')
                where p.post_type = 'attachment' and p."ID" = any(@ids)
                group by p."ID", p.post_mime_type
                """;
            var list = new List<WpAttachment>();
            await using var cmd = new NpgsqlCommand(sql, wp);
            cmd.Parameters.AddWithValue("ids", ids);
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
                list.Add(new WpAttachment(Convert.ToInt64(r[0]), r.GetString(1),
                    r.IsDBNull(2) ? null : r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3), r.IsDBNull(4) ? null : r.GetString(4)));
            return list;
        }

        // ── helpers ────────────────────────────────────────────────────────────────

        private static string? Meta(Dictionary<(long, string), string> meta, long postId, string key)
            => meta.TryGetValue((postId, key), out var v) ? v : null;

        private static IEnumerable<long> GalleryIds(string? csv)
            => (csv ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => long.TryParse(s, out var id) ? id : 0).Where(id => id > 0);

        private static DateTime? Utc(NpgsqlDataReader r, int i)
        {
            if (r.IsDBNull(i)) return null;
            var value = Convert.ToDateTime(r[i]);
            return value.Year < 1971 ? null : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        /// <summary>Keeps the WordPress slug when it is already clean (so old URLs map 1:1), otherwise builds one; always unique.</summary>
        private static string UniqueSlug(string wpSlug, string name, HashSet<string> used)
        {
            var decoded = Uri.UnescapeDataString(wpSlug ?? "").Trim().ToLowerInvariant();
            var baseSlug = SlugHelper.IsValid(decoded) ? decoded : SlugHelper.ToSlug(name);
            var slug = baseSlug;
            for (var n = 2; !used.Add(slug); n++) slug = $"{baseSlug}-{n}";
            return slug;
        }

        /// <summary>First sentences of text up to maxLength characters.</summary>
        private static string Summarize(string text, int maxLength)
        {
            if (text.Length <= maxLength) return text;
            var cut = text[..maxLength];
            var end = cut.LastIndexOf(". ", StringComparison.Ordinal);
            return end > maxLength / 2 ? cut[..(end + 1)] : cut[..cut.LastIndexOf(' ')].TrimEnd(',', ';', ':') + "…";
        }

        private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max];
        private static string? NullIfEmpty(string? s) => string.IsNullOrWhiteSpace(s) ? null : s;

        // WordPress stores attachment metadata as PHP-serialized arrays. The first "width"/"height" are the original's.
        private static int? PhpInt(string? serialized, string key)
        {
            if (serialized == null) return null;
            var m = Regex.Match(serialized, $@"s:\d+:""{Regex.Escape(key)}"";i:(\d+);");
            return m.Success ? int.Parse(m.Groups[1].Value) : null;
        }

        private static string? PhpSizeFile(string? serialized, string size)
        {
            if (serialized == null) return null;
            var m = Regex.Match(serialized, $@"s:\d+:""{Regex.Escape(size)}"";a:\d+:\{{s:4:""file"";s:\d+:""([^""]+)""");
            return m.Success ? m.Groups[1].Value : null;
        }
    }
}
