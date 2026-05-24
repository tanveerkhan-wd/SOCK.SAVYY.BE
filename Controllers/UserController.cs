using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SockSavvy.Models;

namespace SockSavvy.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly SockSavvyDbContext _context;
        public UserController(SockSavvyDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Select(u => new {
                    u.Id,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    FullName = u.FirstName+ " " + u.LastName,
                    u.PhoneNumber,
                    u.IsActive,
                    u.CreatedAt,
                    u.UpdatedAt,
                    Role = string.Join(",", u.UserRoles.Select(ur => ur.Role.Name))
                })
                .ToListAsync();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Where(u => u.Id == id)
                .Select(u => new {
                    u.Id,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.PhoneNumber,
                    u.IsActive,
                    u.CreatedAt,
                    u.UpdatedAt,
                    Role = string.Join(",", u.UserRoles.Select(ur => ur.Role.Name))
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] AddUserDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("This email address is already taken.");

            if (await _context.Users.AnyAsync(u => u.PhoneNumber == dto.PhoneNumber))
                return BadRequest("This phone number is already taken.");

            var user = new User
            {
                Email = dto.Email,
                Password = PasswordHelper.HashPassword("DP123!"),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);
            if (role == null)
                return StatusCode(500, "Default role 'User' not found in database.");
            // Assign the role to the user
            user.UserRoles = new List<UserRole>
            {
                new UserRole
                {
                    User = user, // optional, EF can infer
                    Role = role
                }
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.PhoneNumber,
                user.IsActive,
                Role = string.Join(",", user.UserRoles.Select(ur => ur.Role.Name))
            });

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] AddUserDto dto)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound("User Not Found!");

            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != user.Email)
            {
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id))
                    return BadRequest("This email address is already taken.");
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber) && dto.PhoneNumber != user.PhoneNumber)
            {
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id))
                    return BadRequest("This phone number is already taken.");
            }

            user.Email = dto.Email ?? user.Email;
            user.FirstName = dto.FirstName ?? user.FirstName;
            user.LastName = dto.LastName ?? user.LastName;
            user.PhoneNumber = dto.PhoneNumber ?? user.PhoneNumber;
            user.IsActive = dto.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(dto.Role))
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role);
                if (role == null)
                    return StatusCode(500, $"Role '{dto.Role}' not found in database.");

                // Remove existing UserRoles
                _context.UserRoles.RemoveRange(user.UserRoles);

                // Assign new role
                user.UserRoles = new List<UserRole>
                {
                    new UserRole
                    {
                        UserId = user.Id,
                        RoleId = role.Id
                    }
                };
            }

            // Update the user in the database
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            // Return updated user details
            return Ok(new
            {
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.PhoneNumber,
                user.IsActive,
                Role = string.Join(",", user.UserRoles.Select(ur => ur.Role.Name))
            });
        }

    }
}
