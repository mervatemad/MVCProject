using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCProject.Models
{
    public class User
    {
        [Key]
        [DisplayName("User ID")]
        public int UserId { get; set; }

        [Required]
        [MinLength(3)]
        [DisplayName("First Name")]
        public string UserFirstName { get; set; }

        [Required]
        [MinLength(3)]
        [DisplayName("Last Name")]
        public string UserLastName { get; set; }

        [EmailAddress]
        public string Email { get; set; } = "mail@example.com";

        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "123456789";

        [NotMapped]
        [Compare("Password")]
        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        
    }
}
