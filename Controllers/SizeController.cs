using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/product-attributes/[controller]")]
    public class SizeController: ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public SizeController(SockSavvyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Size>>> GetSize()
        {
            var list = await _context.Sizes.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> AddSize([FromBody] AddSizeDto dto)
        {
            var size = new Size
            {
                Name = dto.Name,
                Region = "IN"
            };
            _context.Sizes.Add(size);
            await _context.SaveChangesAsync();
            return Ok(size);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSize(int id)
        {
            var size = await _context.Sizes.FirstOrDefaultAsync(u => u.Id == id);

            if (size == null)
            {
                return NotFound("Category not found.");
            }
            _context.Sizes.Remove(size);
            await _context.SaveChangesAsync();

            return Ok(size);
        }
    }
}
