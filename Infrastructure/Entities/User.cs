using System.ComponentModel.DataAnnotations;

namespace studio_portal_apis.Infrastructure.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string ConfirmPasswordHash { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
