using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name Is Requried")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email Is Requried")]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password Is Requried")]
        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Customer"; //Default customer

    }
}
