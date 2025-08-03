using Microsoft.AspNetCore.Identity;

namespace T.Models
{
    public class AppUser : IdentityUser
    {

        public byte[]? ProfilePicture { get; set; }
    }

}