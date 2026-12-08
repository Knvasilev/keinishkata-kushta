using System.ComponentModel.DataAnnotations;

namespace KeinishkataKushta.Models
{
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "ContactNameRequired")]
        [StringLength(200, ErrorMessage = "ContactNameLength")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "ContactEmailRequired")]
        [EmailAddress(ErrorMessage = "ContactEmailInvalid")]
        [StringLength(200, ErrorMessage = "ContactEmailLength")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "ContactPhoneLength")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "ContactMessageRequired")]
        [StringLength(4000, ErrorMessage = "ContactMessageLength")]
        public string Message { get; set; } = string.Empty;
    }
}
