using System.ComponentModel.DataAnnotations;

namespace GiftLove.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string PhoneNumber { get; set; } = "";

        [Range(10, 80)]
        public int Age { get; set; }

        [Required]
        public string Password { get; set; } = "";
    }
}