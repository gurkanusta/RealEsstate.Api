using System.ComponentModel.DataAnnotations;

namespace RealEsstate.Api.DTOs
{
    public class ListingCreateRequest
    {
        [Required, MaxLength(120)]
        public string Title { get; set; } = null!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        
        [Required, MaxLength(10)]
        public string Type { get; set; } = "Rent";

        [Required, MaxLength(60)]
        public string City { get; set; } = null!;

        [Required, MaxLength(60)]
        public string District { get; set; } = null!;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }
    }
}
