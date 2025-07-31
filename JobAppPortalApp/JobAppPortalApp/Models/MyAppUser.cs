using Microsoft.AspNetCore.Identity;
namespace JobAppPortalApp.Models
{
    public class MyAppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Role { get; set; }  // Example: "Admin", "Recruiter", "Candidate"
    }
}
