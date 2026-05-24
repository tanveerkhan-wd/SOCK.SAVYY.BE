using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/product-attributes/[controller]")]
    public class ColorController : ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public ColorController(SockSavvyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Color>>> GetColor()
        {
            var list = await _context.Colors.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> AddColor([FromBody] AddColorDto dto)
        {
            var color = new Color
            {
                Name = dto.Name,
                HexCode = dto.HexCode,
            };
            _context.Colors.Add(color);
            await _context.SaveChangesAsync();
            return Ok(color);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSize(int id)
        {
            var color = await _context.Colors.FirstOrDefaultAsync(u => u.Id == id);

            if (color == null)
            {
                return NotFound("Color not found.");
            }
            _context.Colors.Remove(color);
            await _context.SaveChangesAsync();

            return Ok(color);
        }
    }
}
