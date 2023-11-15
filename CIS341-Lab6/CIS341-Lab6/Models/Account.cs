using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Account
    {
        public int AccountId { get; set; } //PK

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string? Email { get; set; }

        [Required]
        [Display(Name = "Name")]
        [DataType(DataType.MultilineText)]
        public string? Name { get; set; }

        [Required]
        [Display(Name = "Password")]
        [DataType(DataType.Password)]
        [StringLength(24, ErrorMessage = "Password must be between 6 and 24 characters", MinimumLength = 6)]
        public string? Password { get; set; }

        [Required]
        public string? Role { get; set; }

        // Navigation Properties
        public ICollection<Post>? Posts { get; set; } //One Account to many Posts
        public ICollection<Comment>? Comments { get; set; } //One Account to Many Comments
        public ICollection<Reaction>? Reactions { get; set; } //One Account to Many Reactions
    }
}
