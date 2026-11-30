using Microsoft.EntityFrameworkCore;
using Pharmaplast.Domain.Constants;
using Pharmaplast.Domain.IRepository;

namespace Pharmaplast.Application.Helpers
{
    /// <summary>
    /// Loads the stored translations of a set of entities for one language. Services call Get(...) and fall back to the
    /// English value when a field has no translation, so a half-translated catalogue never shows empty text.
    /// </summary>
    public sealed class TranslationOverlay
    {
        private readonly Dictionary<(int Id, string Field), string> _values;
        private TranslationOverlay(Dictionary<(int, string), string> values) => _values = values;

        public static readonly TranslationOverlay Empty = new(new());

        public static async Task<TranslationOverlay> LoadAsync(IUnitOfWork unitOfWork, string? lang, string entityType, ICollection<int> ids)
        {
            if (!Languages.UsesOverlay(lang) || ids.Count == 0) return Empty;
            var rows = await unitOfWork.Translations
                .FindAllQueryable(t => t.EntityType == entityType && t.Lang == lang && ids.Contains(t.EntityId))
                .AsNoTracking()
                .Select(t => new { t.EntityId, t.Field, t.Value })
                .ToListAsync();
            return new TranslationOverlay(rows.ToDictionary(r => (r.EntityId, r.Field), r => r.Value));
        }

        /// <summary>The translation of (id, field), or the English fallback.</summary>
        public string? Get(int id, string field, string? english)
            => _values.TryGetValue((id, field), out var value) && !string.IsNullOrWhiteSpace(value) ? value : english;
    }
}
