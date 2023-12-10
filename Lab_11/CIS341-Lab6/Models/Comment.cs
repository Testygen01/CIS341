using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CIS341_Lab6.Models
{
    public class Comment
    {
        //PK
        public int CommentId { get; set; }

        //Foreign Keys
        public int AccountId { get; set; }

        [ForeignKey(nameof(ParentComment))]
        public int? ParentCommentId { get; set; } = null!;

        public int PostId { get; set; }

        [Required]
        [StringLength(10000)]
        [Display(Name = "Content")]
        public string? Content { get; set; }



        //Navigation Properties
        public Account Author { get; set; } = null!;
        public Post Post { get; set; } = null!;
        public Comment? ParentComment { get; set; } 
        public ICollection<Comment> Replies { get; set; } = null!;
        public ICollection<CommentReaction> Reactions { get; set; } = null!;
    }
}
