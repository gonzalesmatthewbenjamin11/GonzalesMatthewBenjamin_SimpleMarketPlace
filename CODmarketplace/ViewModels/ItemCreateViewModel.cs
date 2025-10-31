// ViewModels/ItemCreateViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace CODmarketplace.ViewModels
{
    // Used for both creating and editing item listings via forms
    public class ItemCreateViewModel
    {
        // Needed for Edit so the form posts back the correct record
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0, 999999)]
        public decimal Price { get; set; }

        [StringLength(300)]
        [Display(Name = "Image URL (optional)")]
        public string? ImageUrl { get; set; }
    }
}
