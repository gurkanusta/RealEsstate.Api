using System.Text.Json.Serialization;

namespace RealEsstate.Api.Models
{
    public class ListingDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Type { get; set; } = null!;
        public string City { get; set; } = null!;
        public string District { get; set; } = null!;
        public string? ImageUrl { get; set; }
        
        [JsonPropertyName("createdAtUtc")]
        public DateTime CreatedAtUtc { get; set; }
        
        [JsonIgnore]
        public DateTime CreatedAt => CreatedAtUtc;
        
        [JsonIgnore]
        public bool IsActive { get; set; } = true;
    }
}
