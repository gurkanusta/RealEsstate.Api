using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEsstate.Api.Data;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Models;
using System.Security.Claims;
using System.Linq;
using System.IO;


namespace RealEsstate.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ListingsController(AppDbContext db)
        {
            _db = db;
        }

        
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ListingCreateRequest req)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr))
                return Unauthorized("Token icinde user id yok.");

            var userId = int.Parse(userIdStr);

            var userExists = await _db.Users.AnyAsync(x => x.Id == userId);
            if (!userExists) return Unauthorized("Kullanici bulunamadi.");

            var listing = new Listing
            {
                Title = req.Title.Trim(),
                Description = req.Description?.Trim(),
                Price = req.Price,
                Type = req.Type.Trim(),
                City = req.City.Trim(),
                District = req.District.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(req.ImageUrl) ? null : req.ImageUrl.Trim(),
                OwnerUserId = userId,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.Listings.Add(listing);
            await _db.SaveChangesAsync();

            var res = new ListingResponse
            {
                Id = listing.Id,
                Title = listing.Title,
                Description = listing.Description,
                Price = listing.Price,
                Type = listing.Type,
                City = listing.City,
                District = listing.District,
                ImageUrl = listing.ImageUrl,
                OwnerUserId = listing.OwnerUserId,
                CreatedAtUtc = listing.CreatedAtUtc
            };

            return Ok(res);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var listing = await _db.Listings.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            
            if (listing is null) return NotFound("Ilan bulunamadi.");

            var res = new ListingResponse
            {
                Id = listing.Id,
                Title = listing.Title,
                Description = listing.Description,
                Price = listing.Price,
                Type = listing.Type,
                City = listing.City,
                District = listing.District,
                ImageUrl = listing.ImageUrl,
                OwnerUserId = listing.OwnerUserId,
                CreatedAtUtc = listing.CreatedAtUtc
            };

            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
    [FromQuery] string? city,
    [FromQuery] string? type,
    [FromQuery] decimal? minPrice,
    [FromQuery] decimal? maxPrice,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var query = _db.Listings.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
            {
                var c = city.Trim();
                query = query.Where(x => x.City == c);
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                var t = type.Trim();
                query = query.Where(x => x.Type == t);
            }

            if (minPrice.HasValue)
                query = query.Where(x => x.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(x => x.Price <= maxPrice.Value);

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ListingResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Price = x.Price,
                    Type = x.Type,
                    City = x.City,
                    District = x.District,
                    ImageUrl = x.ImageUrl,
                    OwnerUserId = x.OwnerUserId,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync();

            return Ok(new
            {
                page,
                pageSize,
                total,
                items
            });
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _db.Listings.FirstOrDefaultAsync(x => x.Id == id);
            if (listing is null) return NotFound("Ilan bulunamadi.");

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr))
                return Unauthorized("Token icinde user id yok.");

            var userId = int.Parse(userIdStr);
            var isAdmin = User.IsInRole("Admin");
            var isOwner = listing.OwnerUserId == userId;

            if (!isAdmin && !isOwner)
                return Forbid(); 

            _db.Listings.Remove(listing);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Ilan silindi", id });
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ListingUpdateRequest req)
        {
            var listing = await _db.Listings.FirstOrDefaultAsync(x => x.Id == id);
            if (listing is null) return NotFound("Ilan bulunamadi.");

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr))
                return Unauthorized("Token icinde user id yok.");

            var userId = int.Parse(userIdStr);
            var isAdmin = User.IsInRole("Admin");
            var isOwner = listing.OwnerUserId == userId;

            if (!isAdmin && !isOwner)
                return Forbid(); 

            listing.Title = req.Title.Trim();
            listing.Description = req.Description?.Trim();
            listing.Price = req.Price;
            listing.Type = req.Type.Trim();
            listing.City = req.City.Trim();
            listing.District = req.District.Trim();
            listing.ImageUrl = string.IsNullOrWhiteSpace(req.ImageUrl) ? null : req.ImageUrl.Trim();

            await _db.SaveChangesAsync();

            var res = new ListingResponse
            {
                Id = listing.Id,
                Title = listing.Title,
                Description = listing.Description,
                Price = listing.Price,
                Type = listing.Type,
                City = listing.City,
                District = listing.District,
                ImageUrl = listing.ImageUrl,
                OwnerUserId = listing.OwnerUserId,
                CreatedAtUtc = listing.CreatedAtUtc
            };

            return Ok(res);
        }

        [Authorize]
        [HttpPost("{id:int}/photo")]
        [RequestSizeLimit(10_000_000)] 
        public async Task<IActionResult> UploadPhoto(int id, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Dosya bos.");

            var listing = await _db.Listings.FirstOrDefaultAsync(x => x.Id == id);
            if (listing is null) return NotFound("Ilan bulunamadi.");

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdStr))
                return Unauthorized("Token icinde user id yok.");

            var userId = int.Parse(userIdStr);
            var isAdmin = User.IsInRole("Admin");
            var isOwner = listing.OwnerUserId == userId;

            if (!isAdmin && !isOwner)
                return Forbid();

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (string.IsNullOrWhiteSpace(ext) || !allowed.Contains(ext))
                return BadRequest("Sadece jpg/jpeg/png/webp.");

            var uploadsRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "listings", id.ToString());
            Directory.CreateDirectory(uploadsRoot);

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var fullPath = Path.Combine(uploadsRoot, fileName);

            await using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            listing.ImageUrl = $"/uploads/listings/{id}/{fileName}";
            await _db.SaveChangesAsync();

            return Ok(new { message = "Fotograf yuklendi", listing.Id, listing.ImageUrl });
        }
    }
}
