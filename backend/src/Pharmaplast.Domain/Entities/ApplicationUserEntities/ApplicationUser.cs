using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Pharmaplast.Domain.Entities.ApplicationUserEntities
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(200)]
        public string FirstName { get; set; } = null!;
        [Required, MaxLength(200)]
        public string LastName { get; set; } = null!;
        public string? ImagePath { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; }

        public virtual ICollection<ApplicationUserRole> UsersRoles { get; set; } = new List<ApplicationUserRole>();
    }
}
