using System.ComponentModel.DataAnnotations;

namespace RealEsstate.Api.Models
{
    public class ListingFormModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(120, ErrorMessage = "Title cannot exceed 120 characters")]
        public string Title { get; set; } = null!;

        [MaxLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; } = "Rent";

        [Required(ErrorMessage = "City is required")]
        [MaxLength(60, ErrorMessage = "City cannot exceed 60 characters")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "District is required")]
        [MaxLength(60, ErrorMessage = "District cannot exceed 60 characters")]
        public string District { get; set; } = null!;

        [MaxLength(500, ErrorMessage = "Image URL cannot exceed 500 characters")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
