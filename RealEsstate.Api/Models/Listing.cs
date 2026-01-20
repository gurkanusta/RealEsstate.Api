using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEsstate.Api.Models
{
    public class Listing
    {
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Title { get; set; } = null!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

       
        [Required, MaxLength(10)]
        public string Type { get; set; } = "Rent";

        [Required, MaxLength(60)]
        public string City { get; set; } = null!;

        [Required, MaxLength(60)]
        public string District { get; set; } = null!;

        
        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        
        public int OwnerUserId { get; set; }
        public User OwnerUser { get; set; } = null!;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
