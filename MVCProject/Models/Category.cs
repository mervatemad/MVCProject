using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MVCProject.Models
{
    public class Category
    {
        [Key]
        [DisplayName("Category ID")]
        public int CategoryId { get; set; }

        [MaxLength(30)]
        public string? CategoryName { get; set; }

        [MaxLength(200)]
        public string? CategoryDescription { get; set; } 

        public virtual ICollection<Product> Products { get; set; }=new List<Product>();
    }
}
