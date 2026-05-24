using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SockSavvy.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Sku { get; set; }

        public string? Description { get; set; }

        [Required]  
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CostPrice { get; set; }
        [Required]
        public int StockQuantity { get; set; }

        [Required]
        [StringLength(20)]
        public int Status { get; set; } // e.g., Active =1, Inactive=2, OutOfStock=3

        public string? Material { get; set; }
        [StringLength(50)]
        public string? Pattern { get; set; } // e.g., Striped, Solid

        [StringLength(50)]
        public string? Type { get; set; } // e.g., Crew, Ankle

        [StringLength(20)]
        public string? Gender { get; set; } // e.g., Unisex, Men, Women

        public string? CareInstructions { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Weight { get; set; } // For shipping

        public bool IsFeatured { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public int? BrandId { get; set; }
        public Brand Brand { get; set; }

        public int? CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
        public ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    }

    // Category Model
    public class Category
    { 
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    // Brand Model
    public class Brand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public string LogoUrl { get; set; }

        public string Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    // Size Model
    public class Size
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Region { get; set; }

        public ICollection<ProductSize> ProductSizes { get; set; } = new List<ProductSize>();
    }

    // Color Model
    public class Color
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(7)]
        public string HexCode { get; set; }

        public ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
    }


    // Tag Model
    public class Tag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } // e.g., "athletic", "cotton", "comfort"

        public ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    }


    // ProductSize Junction Model
    public class ProductSize
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int SizeId { get; set; }
        public Size Size { get; set; }

        [Required]
        public int StockQuantity { get; set; }
    }

    // ProductColor Junction Model
    public class ProductColor
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int ColorId { get; set; }
        public Color Color { get; set; }

        [Required]
        public int StockQuantity { get; set; }
    }

    // ProductImage Model
    public class ProductImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        [Required]
        [StringLength(255)]
        public string ImageUrl { get; set; }

        public bool IsThumbnail { get; set; } = false;
    }

    // ProductTag Junction Model
    public class ProductTag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int TagId { get; set; }
        public Tag Tag { get; set; }
    }
}