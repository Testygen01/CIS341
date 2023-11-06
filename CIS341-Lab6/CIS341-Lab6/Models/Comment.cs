using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Comment
    {
        public int CommentId { get; set; } //PK

        [Required]
        [Display(Name = "Author")]
        public Account? Author { get; set; }//Navigation property

        [Required]
        [DataType(DataType.MultilineText)]
        [StringLength(500, ErrorMessage = "Comment must not exceed 500 characters")]
        public string? Content { get; set; }

        //Navigation Properties
        public ICollection<Comment>? Replies {  get; set; }
        public Comment? ParentComment { get; set; }
        public ICollection<Reaction>? Reactions { get; set;}
    }
}
