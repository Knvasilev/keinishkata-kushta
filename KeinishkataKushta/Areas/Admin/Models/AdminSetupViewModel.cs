using System.ComponentModel.DataAnnotations;

namespace KeinishkataKushta.Web.Areas.Admin.Models;

public class AdminSetupViewModel
{
    [Required(ErrorMessage = "UsernameRequired")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "UsernameLength")]
    [RegularExpression(@"^[A-Za-z0-9._-]+$", ErrorMessage = "UsernameCharacters")]
    [Display(Name = "Username")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "PasswordRequired")]
    [MinLength(12, ErrorMessage = "PasswordLength")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "PasswordConfirmRequired")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "PasswordsMismatch")]
    [Display(Name = "PasswordConfirm")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
