using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCProject.Models
{
    public class Product
    {
        [Key] 
        public int ProductId { get; set; }

        [Required]
        [MaxLength(20)]
        [DisplayName("Product Title")]
        public string ProductTitle { get; set; }

        [MaxLength(200)]
        [DisplayName(" Description")]
        public string ProductDescription { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public double Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }

        [DisplayName("Product Image")]
        [DataType(DataType.ImageUrl)]
        public string ImagePath { get; set; } = "URL";

        [ForeignKey("CategoryId")]
        public int CategoryId {  get; set; }
        public virtual Category? Categories { get; set; }
    }
}
