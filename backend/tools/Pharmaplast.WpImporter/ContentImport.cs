using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Npgsql;
using Pharmaplast.Application.Helpers;
using Pharmaplast.Domain.Entities.ContentEntities;
using Pharmaplast.Domain.Entities.MediaEntities;
using Pharmaplast.Domain.Enums;

namespace Pharmaplast.WpImporter
{
    /// <summary>
    /// Page content of the old site (Home, About, Careers, Contact, sliders) -> ContentItems; blog/event posts -> Posts.
    /// The old pages are Elementor layouts, so each block is read from a KNOWN widget id (see old-site-pages.md).
    /// Short Arabic headings are written here; long texts stay English-only unless the old site had Arabic.
    /// </summary>
    public partial class WordPressImporter
    {
        private const long HomePage = 7011, AboutPage = 2442, CareersPage = 8813, ContactPage = 2689;
        private readonly Dictionary<string, MediaFile> _mediaByPath = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<ContentItem> _content = new();
        private readonly Dictionary<string, int> _sectionOrder = new();

        private async Task<(int Items, int Posts)> ImportSiteContentAsync(NpgsqlConnection wp, Dictionary<long, MediaFile> mediaByWpId, ISet<string> referencedFiles)
        {
            foreach (var m in mediaByWpId.Values) _mediaByPath[m.StoragePath] = m;

            var home = await WidgetsAsync(wp, HomePage);
            var about = await WidgetsAsync(wp, AboutPage);
            var careers = await WidgetsAsync(wp, CareersPage);
            var contact = await WidgetsAsync(wp, ContactPage);

            // ── Home ──────────────────────────────────────────────────────────────
            foreach (var slide in await RevSlidesAsync(wp, "main-home"))
                Add("home.hero", title: slide.Title, arTitle: slide.Title == "Pharmaplast" ? "فارمابلاست" : null, subtitle: slide.Subtitle, arSubtitle: ArHero(slide.Subtitle), image: await MediaAsync(wp, slide.Image),
                    link: MapLink(slide.ButtonLink), linkText: slide.ButtonText, arLinkText: ArButton(slide.ButtonText));

            foreach (var tab in Items(home["9ee925b"], "ekit_slider_tab_items"))
                Add("home.facility", title: Str(tab, "ekit_slider_title"), arTitle: ArFacility(Str(tab, "ekit_slider_title")),
                    image: await MediaAsync(wp, ImagePath(tab, "ekit_slider_thumbs_image")));

            Add("home.event", title: PlainTitle(home["8747317"]), arTitle: "التقِ بنا في معرض ميديكا، دوسلدورف، ألمانيا!",
                image: await MediaAsync(wp, ImagePath(home["b8ab19c"], "image")));
            foreach (var tab in Items(home["f3e95bd"], "ekit_slider_tab_items"))
                foreach (var path in await TemplateImagesAsync(wp, $"dynamic-content-widget-f3e95bd-{Str(tab, "_id")}"))
                    Add("home.event-gallery", image: await MediaAsync(wp, path));

            Add("home.featured", title: PlainTitle(home["e9c9b39"]), subtitle: Plain(Str(home["e9c9b39"], "text")),
                arSubtitle: "اكتشف منتجاتنا المميزة وعروضنا",
                body: Html(Str(home["7516c9c"], "editor"), referencedFiles), video: Str(home["f1200c9"], "youtube_url"),
                link: "/category/tubular-net-bandages", linkText: "View products", arLinkText: "عرض المنتجات");

            foreach (var (img, heading) in new[] { ("c638a1f", "c832a9d"), ("4047069", "c44106b"), ("3ed26db", "0bc0384"), ("0eba3b3", "3bdbd45") })
                Add("home.best-sellers", title: PlainTitle(home[heading]), image: await MediaAsync(wp, ImagePath(home[img], "image")),
                    link: MapLink(LinkUrl(home[img])));

            foreach (var (id, ar) in new[] { ("310a2e3", "الكتالوج الكامل للمستشفيات"), ("4c933d9", "الكتالوج الكامل لمنتجات التجزئة") })
                Add("home.catalogues", title: Plain(Str(home[id], "text")), arTitle: ar, link: MapLink(LinkUrl(home[id])));

            foreach (var (id, ar) in new[] { ("c36a758", "خط إنتاج"), ("2e79ae5", "عميل"), ("a222124", "دولة حول العالم"), ("4ab20f7", "براءة اختراع") })
            {
                var w = home[id];
                Add("home.stats", title: Capitalize(Plain(Str(w, "title"))), arTitle: ar,
                    subtitle: $"{Str(w, "prefix")}{Str(w, "ending_number")}{Str(w, "suffix")}".Trim());
            }

            // ── About ─────────────────────────────────────────────────────────────
            var introLines = Plain(Str(about["240744c"], "title"), keepLines: true).Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            Add("about.intro", title: introLines.FirstOrDefault(), subtitle: introLines.Skip(1).FirstOrDefault(),
                arTitle: "فارمابلاست، شركة رائدة عالميًا في منتجات العناية بالجروح ومستحضرات التجميل",
                arSubtitle: "رعاية جودة جروح المرضى هي رسالة شركتنا",
                body: Html(Str(about["240744c"], "text"), referencedFiles), video: Str(about["5177216"], "youtube_url"));

            var introVideo = ImagePath(about["d10a439"], "image");   // an .mp4 placed in an image widget
            Add("about.sections", title: "Our story", arTitle: "قصتنا", body: Html(Str(about["aaf62ad"], "editor"), referencedFiles),
                video: introVideo != null && CopyFile(introVideo) ? "/uploads/" + introVideo : null);
            Add("about.sections", title: "85 production lines", arTitle: "85 خط إنتاج", body: Html(Str(about["6078433"], "editor"), referencedFiles),
                image: await MediaAsync(wp, ImagePath(about["4ed8c01"], "image")));
            Add("about.sections", title: "Certified quality", arTitle: "جودة معتمدة", body: Html(Str(about["cb7f5e9"], "editor"), referencedFiles),
                image: await MediaAsync(wp, ImagePath(about["8dc6ffb"], "image")));
            Add("about.sections", title: PlainTitle(about["291fdaf"]), arTitle: "بيان سياسة العمل الأساسية لمجلس رعاية الغابات (FSC)",
                body: Html(Str(about["1fff82b"], "editor"), referencedFiles), image: await MediaAsync(wp, ImagePath(about["4c92682"], "image")));
            Add("about.sections", title: PlainTitle(about["91772f9"]), arTitle: PlainTitle(about["eebfe93"]),
                body: Html(Str(about["c22da9c"], "editor"), referencedFiles), arBody: Html(Str(about["4d403a1"], "editor"), referencedFiles));

            // ── Careers ───────────────────────────────────────────────────────────
            foreach (var (title, image, text, button) in new[] { ("d69adf4", "4395adf", "a500f54", "66a90ff"), ("2db7431", "b83f9f0", "df37b50", "010f6ac") })
                Add("careers.jobs", title: PlainTitle(careers[title]), body: Html(Str(careers[text], "editor"), referencedFiles),
                    image: await MediaAsync(wp, ImagePath(careers[image], "image")),
                    link: MapLink(LinkUrl(careers[button])), linkText: Plain(Str(careers[button], "text")), arLinkText: "قدّم الآن");

            // ── Contact: "heading" (Address/Phone/Email) followed by a text block, in page order ─────────
            string? label = null;
            foreach (var w in contact.Values)
            {
                var type = w.GetProperty("__type").GetString();
                if (type == "heading") label = PlainTitle(w);
                else if (type == "text-editor" && label != null)
                {
                    var kind = label.ToLowerInvariant();
                    var text = Plain(Str(w, "editor"), keepLines: true);
                    var lines = kind == "address" ? new[] { text.Replace('\n', ' ').Trim() }
                        : Regex.Split(text, @"\s+").Where(s => s.Length > 0).Select(s => kind == "phone" ? FormatPhone(s) : s.ToLowerInvariant()).ToArray();
                    Add("contact.details", title: label, arTitle: kind switch { "address" => "العنوان", "phone" => "الهاتف", "email" => "البريد الإلكتروني", _ => null },
                        subtitle: kind, body: string.Join("\n", lines));
                    label = null;
                }
            }
            var firstAddress = _content.FirstOrDefault(c => c.Section == "contact.details" && c.Subtitle == "address")?.Body ?? "Alexandria, Egypt";
            Add("contact.map", title: "Map", link: "https://maps.google.com/maps?q=" + Uri.EscapeDataString(firstAddress) + "&output=embed");

            // ── Footer background: theme option qodef_top_footer_area_background_image (an attachment id) ──
            await using (var cmd = new NpgsqlCommand($"""
                select m.meta_value from {T("options")} o
                join {T("postmeta")} m on m.meta_key = '_wp_attached_file'
                     and m.post_id::text = substring(o.option_value from 's:\d+:"qodef_top_footer_area_background_image";s:\d+:"(\d+)"')
                where o.option_name = 'pharmacare_core_options' limit 1
                """, wp))
                if (await cmd.ExecuteScalarAsync() is string footerImage)
                    Add("site.footer", title: "Footer background", image: await MediaAsync(wp, footerImage));

            db.ContentItems.AddRange(_content);

            // ── Posts ─────────────────────────────────────────────────────────────
            var posts = await ImportPostsAsync(wp, mediaByWpId, referencedFiles);
            await db.SaveChangesAsync();
            return (_content.Count, posts);
        }

        private async Task<int> ImportPostsAsync(NpgsqlConnection wp, Dictionary<long, MediaFile> mediaByWpId, ISet<string> referencedFiles)
        {
            var sql = $"""
                select p."ID", p.post_title, p.post_name, p.post_excerpt, p.post_content, p.post_date_gmt,
                       (select meta_value from {T("postmeta")} where post_id = p."ID" and meta_key = '_thumbnail_id' limit 1),
                       exists (select 1 from {T("term_relationships")} tr join {T("term_taxonomy")} tt on tt.term_taxonomy_id = tr.term_taxonomy_id
                               join {T("terms")} t on t.term_id = tt.term_id
                               where tr.object_id = p."ID" and tt.taxonomy = 'category' and lower(t.name) like 'event%')
                from {T("posts")} p
                where p.post_type = 'post' and p.post_status = 'publish'
                order by p.post_date
                """;
            var rows = new List<(long Id, string Title, string Slug, string? Excerpt, string? Content, DateTime? Date, long Thumb, bool IsEvent)>();
            await using (var cmd = new NpgsqlCommand(sql, wp))
            await using (var r = await cmd.ExecuteReaderAsync())
                while (await r.ReadAsync())
                    rows.Add((Convert.ToInt64(r[0]), r.GetString(1), r.IsDBNull(2) ? "" : r.GetString(2), r.IsDBNull(3) ? null : r.GetString(3),
                        r.IsDBNull(4) ? null : r.GetString(4), Utc(r, 5), long.TryParse(r.IsDBNull(6) ? null : r.GetString(6), out var t) ? t : 0, r.GetBoolean(7)));

            var missingThumbs = rows.Select(r => r.Thumb).Where(id => id > 0 && !mediaByWpId.ContainsKey(id)).Distinct().ToArray();
            foreach (var a in await ReadAttachmentsAsync(wp, missingThumbs))
                if (CopyAttachment(a) is { } m) { mediaByWpId[a.Id] = m; _mediaByPath[m.StoragePath] = m; db.MediaFiles.Add(m); }

            var used = new HashSet<string>();
            foreach (var row in rows)
            {
                var title = WebUtility.HtmlDecode(row.Title).Trim();
                var body = ContentCleaner.Clean(row.Content, referencedFiles);
                var excerpt = ContentCleaner.PlainText(row.Excerpt);
                if (excerpt.Length == 0) excerpt = Summarize(ContentCleaner.PlainText(body), 220);
                db.Posts.Add(new Post
                {
                    Title = Truncate(title, 300),
                    Slug = UniqueSlug(row.Slug, title, used),
                    Kind = row.IsEvent ? PostKind.Event : PostKind.Blog,
                    Excerpt = NullIfEmpty(Truncate(excerpt, 1000)),
                    Body = NullIfEmpty(body),
                    Image = mediaByWpId.GetValueOrDefault(row.Thumb),
                    PublishedAt = row.Date ?? DateTime.UtcNow,
                    LegacyWpId = row.Id,
                    CreationDate = DateTime.UtcNow
                });
            }
            return rows.Count;
        }

        // ── Building content items ─────────────────────────────────────────────

        private void Add(string section, string? title = null, string? arTitle = null, string? subtitle = null, string? arSubtitle = null,
            string? body = null, string? arBody = null, MediaFile? image = null, string? video = null,
            string? link = null, string? linkText = null, string? arLinkText = null)
        {
            var order = _sectionOrder.GetValueOrDefault(section);
            _sectionOrder[section] = order + 1;
            _content.Add(new ContentItem
            {
                Section = section,
                Title = Cut(title, 300), ArTitle = Cut(arTitle, 300),
                Subtitle = Cut(subtitle, 1000), ArSubtitle = Cut(arSubtitle, 1000),
                Body = NullIfEmpty(body), ArBody = NullIfEmpty(arBody),
                Image = image,
                VideoUrl = Cut(video, 500),
                LinkUrl = Cut(link, 500), LinkText = Cut(linkText, 100), ArLinkText = Cut(arLinkText, 100),
                SortOrder = order,
                CreationDate = DateTime.UtcNow
            });
        }

        private static string? Cut(string? s, int max) => string.IsNullOrWhiteSpace(s) ? null : Truncate(s.Trim(), max);

        /// <summary>A media row for an uploads path: reuses one already imported, else the WordPress attachment (with its thumbnail), else the bare file.</summary>
        private async Task<MediaFile?> MediaAsync(NpgsqlConnection wp, string? path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (_mediaByPath.TryGetValue(path, out var existing)) return existing;

            await using (var cmd = new NpgsqlCommand($"select post_id from {T("postmeta")} where meta_key = '_wp_attached_file' and meta_value = @p limit 1", wp))
            {
                cmd.Parameters.AddWithValue("p", path);
                if (await cmd.ExecuteScalarAsync() is { } id)
                {
                    var attachment = (await ReadAttachmentsAsync(wp, new[] { Convert.ToInt64(id) })).FirstOrDefault();
                    if (attachment != null && CopyAttachment(attachment) is { } fromWp)
                    {
                        _mediaByPath[path] = fromWp;
                        db.MediaFiles.Add(fromWp);
                        return fromWp;
                    }
                }
            }

            if (!CopyFile(path)) return null;
            var full = Path.Combine(o.UploadsTarget, path.Replace('/', Path.DirectorySeparatorChar));
            var info = ImageInspector.Inspect(File.ReadAllBytes(full));
            if (info == null) { _warnings.Add($"Not a supported image, skipped: {path}"); return null; }
            var media = new MediaFile
            {
                FileName = Truncate(Path.GetFileName(path), 255), StoragePath = path, ContentType = info.ContentType,
                SizeBytes = new FileInfo(full).Length, Width = info.Width, Height = info.Height, CreationDate = DateTime.UtcNow
            };
            _mediaByPath[path] = media;
            db.MediaFiles.Add(media);
            return media;
        }

        // ── Reading Elementor data ─────────────────────────────────────────────

        /// <summary>Widget id -> settings (plus "__type"), in page order.</summary>
        private async Task<Dictionary<string, JsonElement>> WidgetsAsync(NpgsqlConnection wp, long pageId)
        {
            await using var cmd = new NpgsqlCommand($"select meta_value from {T("postmeta")} where post_id = @id and meta_key = '_elementor_data' order by meta_id desc limit 1", wp);
            cmd.Parameters.AddWithValue("id", pageId);
            var json = (string?)await cmd.ExecuteScalarAsync() ?? "[]";
            var result = new Dictionary<string, JsonElement>();
            void Walk(JsonElement nodes)
            {
                foreach (var n in nodes.EnumerateArray())
                {
                    if (n.TryGetProperty("widgetType", out var type))
                    {
                        // Re-serialise settings with the widget type added, so callers have both in one element.
                        var settings = n.TryGetProperty("settings", out var s) && s.ValueKind == JsonValueKind.Object ? s.GetRawText() : "{}";
                        var merged = settings.Length > 2 ? settings.Insert(1, $"\"__type\":{JsonSerializer.Serialize(type.GetString())},") : $"{{\"__type\":{JsonSerializer.Serialize(type.GetString())}}}";
                        result[n.GetProperty("id").GetString()!] = JsonDocument.Parse(merged).RootElement.Clone();
                    }
                    if (n.TryGetProperty("elements", out var children)) Walk(children);
                }
            }
            Walk(JsonDocument.Parse(json).RootElement);
            return result;
        }

        private async Task<List<string>> TemplateImagesAsync(NpgsqlConnection wp, string templateTitle)
        {
            await using var cmd = new NpgsqlCommand($"""
                select m.meta_value from {T("posts")} p join {T("postmeta")} m on m.post_id = p."ID" and m.meta_key = '_elementor_data'
                where p.post_type = 'elementskit_content' and p.post_title = @t order by p."ID" desc limit 1
                """, wp);
            cmd.Parameters.AddWithValue("t", templateTitle);
            var json = (string?)await cmd.ExecuteScalarAsync();
            return json == null ? new() : UploadPaths().Matches(json.Replace("\\/", "/")).Select(m => m.Groups[1].Value).Distinct().ToList();
        }

        private record RevSlide(string? Title, string? Subtitle, string? Image, string? ButtonText, string? ButtonLink);

        private async Task<List<RevSlide>> RevSlidesAsync(NpgsqlConnection wp, string alias)
        {
            await using var cmd = new NpgsqlCommand($"""
                select s.params, s.layers from {T("revslider_slides")} s join {T("revslider_sliders")} r on r.id = s.slider_id
                where r.alias = @a order by s.slide_order
                """, wp);
            cmd.Parameters.AddWithValue("a", alias);
            var slides = new List<RevSlide>();
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                var image = UploadPaths().Match(r.GetString(0).Replace("\\/", "/")) is { Success: true } m ? m.Groups[1].Value : null;
                var texts = new List<string>();
                string? buttonText = null, buttonLink = null;
                foreach (var layer in JsonDocument.Parse(r.GetString(1)).RootElement.EnumerateObject())
                {
                    if (layer.Value.ValueKind != JsonValueKind.Object || !layer.Value.TryGetProperty("text", out var t)) continue;
                    var text = t.GetString() ?? "";
                    var button = Regex.Match(text, @"\[pharmacare_core_button[^\]]*?text=""([^""]*)""[^\]]*?link=""([^""]*)""");
                    if (button.Success) { buttonText = button.Groups[1].Value; buttonLink = button.Groups[2].Value; }
                    else if (Plain(text).Length > 0) texts.Add(Plain(text));
                }
                // The brand name layer ("Pharmaplast") is the title; the longer sentence is the subtitle.
                var title = texts.FirstOrDefault(x => x.Length < 30);
                slides.Add(new RevSlide(title, texts.FirstOrDefault(x => x != title), image, buttonText, buttonLink));
            }
            return slides;
        }

        // ── Small helpers ──────────────────────────────────────────────────────

        private static string? Str(JsonElement e, string name)
            => e.ValueKind == JsonValueKind.Object && e.TryGetProperty(name, out var v) ? v.ValueKind switch
            {
                JsonValueKind.String => v.GetString(),
                JsonValueKind.Number => v.GetRawText(),
                _ => null
            } : null;

        private static IEnumerable<JsonElement> Items(JsonElement e, string name)
            => e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array ? v.EnumerateArray() : Enumerable.Empty<JsonElement>();

        private static string? ImagePath(JsonElement e, string name)
        {
            var url = e.TryGetProperty(name, out var img) ? Str(img, "url") : null;
            var m = url == null ? null : UploadPaths().Match(url);
            return m is { Success: true } ? m.Groups[1].Value : null;
        }

        private static string? LinkUrl(JsonElement e) => e.TryGetProperty("link", out var l) ? Str(l, "url")?.Trim(' ', '\t', '•') : null;

        private static string PlainTitle(JsonElement e) => Plain(Str(e, "title"));

        private static string Plain(string? html, bool keepLines = false)
        {
            if (string.IsNullOrEmpty(html)) return "";
            var s = Regex.Replace(html, @"<br\s*/?>|</p>", "\n", RegexOptions.IgnoreCase);
            s = WebUtility.HtmlDecode(Regex.Replace(s, "<[^>]+>", " "));
            return keepLines
                ? string.Join("\n", s.Split('\n').Select(l => Regex.Replace(l, @"\s+", " ").Trim()).Where(l => l.Length > 0))
                : Regex.Replace(s, @"\s+", " ").Trim();
        }

        private static string? Html(string? html, ISet<string> referencedFiles) => NullIfEmpty(ContentCleaner.Clean(html, referencedFiles));

        private static string Capitalize(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s[1..].ToLowerInvariant();

        /// <summary>Old absolute links -> paths of the new site (the frontend adds the language).</summary>
        private static string? MapLink(string? url)
        {
            if (string.IsNullOrWhiteSpace(url) || url == "#") return null;
            var u = Regex.Replace(url.Trim(), @"^https?://(www\.)?(pharmaplast-online\.net|pharma\.local)", "", RegexOptions.IgnoreCase);
            if (!u.StartsWith('/')) return u;                                   // external (Google Drive, Forms...)
            var parts = u.Split('?', '#')[0].Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            return parts switch
            {
                ["product", var slug, ..] => $"/product/{slug}",
                ["product-category", .., var last] => $"/category/{last}",
                ["product"] or ["shop"] => "/products",
                ["about-us"] => "/about",
                ["contact-us"] => "/contact",
                ["careers"] => "/careers",
                _ => "/" + string.Join('/', parts)
            };
        }

        private static string? ArHero(string? en) => en?.Trim() switch
        {
            "A Leader in Global Wound Care And Cosmetics Products" => "شركة رائدة عالميًا في منتجات العناية بالجروح ومستحضرات التجميل",
            "Leading the World in Innovative Patient Wound Care Products" => "نقود العالم في المنتجات المبتكرة للعناية بجروح المرضى",
            _ => null
        };

        private static string? ArButton(string? en) => en switch
        {
            "About Us" => "من نحن",
            "Our Product" or "Our Products" => "منتجاتنا",
            _ => null
        };

        private static string? ArFacility(string? en) => en?.Trim() switch
        {
            "Production Facility" => "منشأة الإنتاج",
            "Warehouses" => "المستودعات",
            "Microbiology Department" => "قسم الميكروبيولوجي",
            "Quality Assurance Department" => "قسم ضمان الجودة",
            "Quality Control Department" => "قسم مراقبة الجودة",
            _ => null
        };

        /// <summary>"002034500264" -> "+20 3 450 0264"; "204-02545643" -> "+20 40 254 5643" (Egyptian landlines).</summary>
        private static string FormatPhone(string raw)
        {
            var d = Regex.Replace(raw, @"\D", "");
            if (d.StartsWith("00")) d = d[2..];
            if (!d.StartsWith("20") || d.Length < 10) return raw;
            var rest = d[2..];
            var areaLength = rest.StartsWith('2') || rest.StartsWith('3') ? 1 : 2;
            var area = rest[..areaLength];
            var number = rest[areaLength..].TrimStart('0') is { Length: >= 7 } n ? n : rest[areaLength..];
            return $"+20 {area} {number[..3]} {number[3..]}";
        }

        [GeneratedRegex(@"wp-content/uploads/([^""'\s?#]+\.(?:png|jpe?g|webp|gif|mp4))", RegexOptions.IgnoreCase)]
        private static partial Regex UploadPaths();
    }
}
