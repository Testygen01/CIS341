using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Post
    {
        [Key]
        public int PostId { get; set; } //PK

        [Required]
        [StringLength(255)]
        [Display(Name = "Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name ="Date Published")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Blog Content")]
        public string Content { get; set; }

        //FK for Account
        public int AccountId { get; set; }
        public Account Author { get; set; }

        //Navigation Properties
        public ICollection<Comment>? Comments { get; set; } //One Post to Many Comments
        public ICollection<Reaction>? Reactions { get; set; } //One Post to Many Comments
        public int LikeCount => Reactions?.Count(r => r.Type == ReactionType.Like) ?? 0;
        public int DislikeCount => Reactions?.Count(r => r.Type == ReactionType.Dislike) ?? 0; 
    }
}
