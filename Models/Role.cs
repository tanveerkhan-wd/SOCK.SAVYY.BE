using System.ComponentModel.DataAnnotations;
namespace SockSavvy.Models;
public class Role
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50, ErrorMessage = "Role name cannot be longer then 50 characters.")]
    public required string Name { get; set; }
}
