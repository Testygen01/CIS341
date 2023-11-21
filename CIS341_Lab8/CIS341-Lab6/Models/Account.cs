using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Account
    {
        //PK
        public int AccountId { get; set; }

        [Required]
        [Display(Name = "Name")]
        public string Name { get; set; } = null!;

        [Display(Name = "EmailAddress")]
        public string Email { get; set; } = null!;

        // Navigation Properties
        public ICollection<Post> Posts { get; set; } = null!;
        public ICollection<Comment> Comments { get; set; } = null!;
        public ICollection<PostReaction> PostReactions { get; set; } = null!;
        public ICollection<CommentReaction> CommentReactions { get; set; } = null!;
    }
}
