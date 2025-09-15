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
        [DisplayName("Category Name")]
        public string? CategoryName { get; set; }

        [MaxLength(200)]
        [DisplayName("Description")]
        public string? CategoryDescription { get; set; } 

        public virtual ICollection<Product> Products { get; set; }=new List<Product>();
    }
}
