using System.ComponentModel.DataAnnotations;

namespace Session02_MVC.DAL
{
    // Base Entity class
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // Category Entity
    public class Category : BaseEntity
    {
        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }

    // Product Entity
    public class Product : BaseEntity
    {
        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(150, ErrorMessage = "Product Name cannot exceed 150 characters")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero")]
        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        // Foreign Key
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
