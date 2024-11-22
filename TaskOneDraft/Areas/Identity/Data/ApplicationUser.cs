using Microsoft.AspNetCore.Identity;

namespace TaskOneDraft.Areas.Identity.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // This will store the role the user registered with
        public string UserRole { get; set; }
    }
}
