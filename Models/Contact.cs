using System;
using System.ComponentModel.DataAnnotations;

namespace NEXUS_SERVICE_MARKETING_SYSTEM.Models
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid Phone Number")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, ErrorMessage = "Message can't exceed 1000 characters")]
        public string Message { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Date Submitted")]
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
