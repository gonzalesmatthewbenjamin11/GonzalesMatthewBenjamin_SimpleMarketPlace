// ViewModels/AddressViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.ViewModels
{
    // Buyer submits shipping address
    public class AddressViewModel
    {
        public int TransactionId { get; set; }

        [Required, StringLength(500)]
        [Display(Name = "Shipping Address")]
        public string Address { get; set; } = string.Empty;
    }
}
