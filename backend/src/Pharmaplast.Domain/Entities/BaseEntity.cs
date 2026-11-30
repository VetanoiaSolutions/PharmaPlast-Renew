using System.ComponentModel.DataAnnotations;

namespace Pharmaplast.Domain.Entities
{
    /// <summary>
    /// Every business entity inherits this: int key + audit columns.
    /// All dates are UTC (Npgsql maps DateTime to "timestamp with time zone" and REJECTS non-UTC values).
    /// </summary>
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public string? CreatedBy { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
