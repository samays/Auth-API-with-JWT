using Microsoft.AspNetCore.Identity;

namespace DotNetKutuphaneler.Models
{
    public sealed class AppUser:IdentityUser<Guid>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
