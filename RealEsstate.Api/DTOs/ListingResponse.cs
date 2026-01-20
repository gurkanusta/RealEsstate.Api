namespace RealEsstate.Api.DTOs
{
    public class ListingResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string Type { get; set; } = null!;
        public string City { get; set; } = null!;
        public string District { get; set; } = null!;
        public string? ImageUrl { get; set; }

        public int OwnerUserId { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
