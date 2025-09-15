using System.ComponentModel.DataAnnotations;

namespace Order.Application.DTOs
{
    public class CreateCustomerDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
