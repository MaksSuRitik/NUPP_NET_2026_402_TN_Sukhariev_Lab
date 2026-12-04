using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models
{
    // Користувач бібліотеки на основі ASP.NET Core Identity
    public class UserModel : IdentityUser
    {
        public string FullName { get; set; } = "";
        public string CardNumber { get; set; } = "";
    }
}
