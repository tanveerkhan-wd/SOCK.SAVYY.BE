using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/product-attributes/[controller]")]
    public class CategoryController: ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public CategoryController(SockSavvyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategory()
        {
            var list = await _context.Categories.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> AddCategory([FromBody] AddCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(u => u.Id == id);

            if(category == null)
            {
                return NotFound("Category not found.");
            }
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(category);
        }
    }
}
