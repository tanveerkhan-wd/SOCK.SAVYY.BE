using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController: ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public ProductController(SockSavvyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsWithAllDetails()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductSizes)
                    .ThenInclude(ps => ps.Size)
                .Include(p => p.ProductColors)
                    .ThenInclude(pc => pc.Color)
                .Include(p => p.Images)
                .Include(p => p.ProductTags)
                    .ThenInclude(pt => pt.Tag)

                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.CostPrice,
                    p.StockQuantity,
                    p.Status,
                    p.Material,
                    p.Pattern,
                    p.Type,
                    p.Gender,
                    p.IsFeatured,

                    p.CreatedAt,
                    p.UpdatedAt,
                    Category = p.Category,
                    Brand = p.Brand,
                    Sizes = p.ProductSizes.Select(ps => new
                    {
                        ps.SizeId,
                        SizeName = ps.Size.Name
                    }),
                    Colors = p.ProductColors.Select(pc => new
                    {
                        pc.ColorId,
                        ColorName = pc.Color.Name
                    }),
                    Images = p.Images
                    .Where(i => i.IsThumbnail)
                    .Select(i => new
                    {
                        i.Id,
                        i.ImageUrl,
                        i.IsThumbnail
                    }),
                    Tags = p.ProductTags.Select(pt => new
                    {
                        pt.TagId,
                        TagName = pt.Tag.Name
                    })
                })
                .ToListAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<ActionResult> AddProduct([FromBody] AddProductDto dto)
        {
            var skuCode = SkuGenerator.GenerateSku();
            var product = new Product
            {
                Name = dto.Name,
                Sku = skuCode,
                Description = dto.Description,
                Price = dto.Price,
                CostPrice = dto.CostPrice,
                StockQuantity = dto.StockQuantity,
                Status = dto.Status,
                Material = dto.Material,
                Pattern = dto.Pattern,
                Type = dto.Type,
                Gender = dto.Gender,
                CareInstructions = dto.CareInstructions,
                Weight = dto.Weight,
                IsFeatured = dto.IsFeatured,
                BrandId = dto.BrandId,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return Ok("added SuccessFully");

        }


    }
}
