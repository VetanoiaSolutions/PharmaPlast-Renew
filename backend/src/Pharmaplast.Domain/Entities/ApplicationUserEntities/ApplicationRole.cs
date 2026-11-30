using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Pharmaplast.Domain.Entities.ApplicationUserEntities
{
    public class ApplicationRole : IdentityRole
    {
        public ApplicationRole() : base() { }
        public ApplicationRole(string roleName) : base(roleName) { }

        [MaxLength(250)]
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public virtual ICollection<ApplicationUserRole> UsersRoles { get; set; } = new List<ApplicationUserRole>();
    }
}
