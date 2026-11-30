using Npgsql;
using Pharmaplast.Domain.Entities.CatalogEntities;

namespace Pharmaplast.WpImporter
{
    /// <summary>
    /// The old "Browse categories" mega menu (nav menu "Extend menu 2"): its order becomes the categories' SortOrder and
    /// the icon of each top-level entry becomes Category.Icon. Categories that were not in the menu are listed after the others.
    /// </summary>
    public partial class WordPressImporter
    {
        private const long CategoryMenuTermId = 185;

        private async Task<(int Ordered, int Icons)> ApplyCategoryMenuAsync(NpgsqlConnection wp, Dictionary<long, Category> categoryByWpId)
        {
            var sql = $"""
                select p.menu_order, oid.meta_value, par.meta_value, f.meta_value
                from {T("posts")} p
                join {T("term_relationships")} tr on tr.object_id = p."ID"
                join {T("term_taxonomy")} tt on tt.term_taxonomy_id = tr.term_taxonomy_id and tt.taxonomy = 'nav_menu' and tt.term_id = @menu
                join {T("postmeta")} obj on obj.post_id = p."ID" and obj.meta_key = '_menu_item_object' and obj.meta_value = 'product_cat'
                join {T("postmeta")} oid on oid.post_id = p."ID" and oid.meta_key = '_menu_item_object_id'
                left join {T("postmeta")} par on par.post_id = p."ID" and par.meta_key = '_menu_item_menu_item_parent'
                left join {T("postmeta")} th on th.post_id = p."ID" and th.meta_key = '_thumbnail_id'
                left join {T("postmeta")} f on f.post_id::text = th.meta_value and f.meta_key = '_wp_attached_file'
                where p.post_type = 'nav_menu_item' and p.post_status = 'publish'
                order by p.menu_order
                """;
            var rows = new List<(int Order, long TermId, bool TopLevel, string? Icon)>();
            await using (var cmd = new NpgsqlCommand(sql, wp))
            {
                cmd.Parameters.AddWithValue("menu", CategoryMenuTermId);
                await using var r = await cmd.ExecuteReaderAsync();
                while (await r.ReadAsync())
                    if (long.TryParse(r.GetString(1), out var termId))
                        rows.Add((r.GetInt32(0), termId, (r.IsDBNull(2) ? "0" : r.GetString(2)) == "0", r.IsDBNull(3) ? null : r.GetString(3)));
            }
            if (rows.Count == 0) return (0, 0);

            var inMenu = new HashSet<long>();
            int icons = 0;
            foreach (var row in rows)
            {
                if (!categoryByWpId.TryGetValue(row.TermId, out var category) || !inMenu.Add(row.TermId)) continue;
                category.SortOrder = row.Order;
                if (row.TopLevel && row.Icon != null && await MediaAsync(wp, row.Icon) is { } icon) { category.Icon = icon; icons++; }
            }
            foreach (var (termId, category) in categoryByWpId)
                if (!inMenu.Contains(termId)) category.SortOrder = 1000 + category.SortOrder;

            await db.SaveChangesAsync();
            return (inMenu.Count, icons);
        }
    }
}
