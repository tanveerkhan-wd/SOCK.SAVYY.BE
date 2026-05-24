using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/product-attributes/[controller]")]
    public class BrandController : ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        private readonly IWebHostEnvironment _environment; // Change object to IWebHostEnvironment
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

        public BrandController(SockSavvyDbContext context, IWebHostEnvironment environment) // Add environment parameter
        {
            _context = context;
            _environment = environment;
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Brand>>> GetBrand()
        {
            var list = await _context.Brands.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> AddBrand([FromForm] AddBrandDto dto)
        {
            if (dto.Logo == null || dto.Logo.Length == 0)
            {
                return BadRequest("Brand data is required. Maybe Check Your Image.");
            }
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(dto.Logo.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest("Invalid file type. Only JPG, JPEG, PNG, and GIF are allowed.");
            }
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(_uploadPath, fileName);
            var relativePath = $"/uploads/{fileName}";

            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.Logo.CopyToAsync(stream);
            }
            var brand = new Brand
            {
                Name = dto.Name.Trim(),
                LogoUrl = relativePath,
                Description = dto.Description?.Trim()
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Message = "Brand and logo uploaded successfully!",
                Data = new
                {
                    brand.Id,
                    brand.Name,
                    brand.LogoUrl,
                    brand.Description
                }
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteBrand(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound($"Brand with ID {id} not found.");
            }

            if (!string.IsNullOrEmpty(brand.LogoUrl))
            {
                var fileName = Path.GetFileName(brand.LogoUrl); // Extract filename from /Uploads/filename
                var filePath = Path.Combine(_uploadPath, fileName);

                // Delete the file if it exists
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Brand with ID {id} deleted successfully." });
        }
    }
}
