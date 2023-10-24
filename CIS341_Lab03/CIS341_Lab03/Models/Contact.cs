using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab03.Models
{
    public class Contact
    {
        [Required]
        public string? Name { get; set; }

        [Required]
        [EmailAddress]
        public string? EmailAddress { get; set; }

        [Required]
        public string? Message { get; set; }
    }
}
