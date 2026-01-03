using Microsoft.AspNetCore.Identity;

namespace ConfigarutionPorject.Entities.Auth
{
    public class AppUser<Guid>:IdentityUser
    {
        public string FullName { get; set; }
    }
}
