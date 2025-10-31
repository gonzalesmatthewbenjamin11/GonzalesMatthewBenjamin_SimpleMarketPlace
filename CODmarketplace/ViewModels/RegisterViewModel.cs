// ViewModels/RegisterViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.ViewModels
{
    // Used to collect registration form data
    public class RegisterViewModel
    {
        [Required, EmailAddress]
        [Display(Name = "Email (must end with @gmail.com)")]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        [Display(Name = "Password (min 8 characters)")]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; } = string.Empty;
    }
}
