using Microsoft.AspNetCore.Identity;

namespace Pharmaplast.Domain.Entities.ApplicationUserEntities
{
    public class ApplicationUserRole : IdentityUserRole<string>
    {
        public ApplicationUser User { get; set; } = null!;
        public ApplicationRole Role { get; set; } = null!;
    }
}
