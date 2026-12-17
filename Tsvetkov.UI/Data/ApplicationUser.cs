using Microsoft.AspNetCore.Identity;

namespace Tsvetkov.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }
    }
}
