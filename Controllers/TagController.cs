using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/product-attributes/[controller]")]
    public class TagController : ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public TagController(SockSavvyDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tag>>> GetTag()
        {
            var list = await _context.Tags.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<ActionResult> AddTag([FromBody] AddTagDto dto)
        {
            var tag = new Tag
            {
                Name = dto.Name
            };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return Ok(tag);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTag(int id)
        {
            var tag = await _context.Tags.FirstOrDefaultAsync(u => u.Id == id);

            if (tag == null)
            {
                return NotFound("Tag not found.");
            }
            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();

            return Ok(tag);
        }
    }
}
