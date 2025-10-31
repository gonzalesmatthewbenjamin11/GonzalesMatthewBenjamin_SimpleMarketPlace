// ViewModels/LoginViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.ViewModels
{
    // Used to collect login form data
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8)]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
