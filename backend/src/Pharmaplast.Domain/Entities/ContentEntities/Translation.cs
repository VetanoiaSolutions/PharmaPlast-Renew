using System.ComponentModel.DataAnnotations;

namespace Pharmaplast.Domain.Entities.ContentEntities
{
    /// <summary>
    /// A translated field of any entity, for the languages that have no column of their own
    /// (English is the source; Arabic uses the Ar* columns). Example: ("Category", 12, "name", "fr") = "Soins avancés des plaies".
    /// </summary>
    public class Translation
    {
        public int Id { get; set; }

        /// <summary>TranslatableTypes.*: "Category", "Product", "ContentItem".</summary>
        [Required, MaxLength(30)] public string EntityType { get; set; } = null!;
        public int EntityId { get; set; }

        /// <summary>TranslatableFields.*: "name", "shortDescription", "title", "subtitle", "body", "linkText"...</summary>
        [Required, MaxLength(40)] public string Field { get; set; } = null!;

        /// <summary>Language code from Languages.Overlay (fr, pl, it, de, pt, ru, cs, es).</summary>
        [Required, MaxLength(5)] public string Lang { get; set; } = null!;

        [Required] public string Value { get; set; } = null!;

        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
    }
}
