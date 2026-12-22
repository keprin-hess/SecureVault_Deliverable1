using Microsoft.AspNetCore.Identity;

namespace SecureVault_Deliverable1.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string AccountRole { get; set; }
    }
}