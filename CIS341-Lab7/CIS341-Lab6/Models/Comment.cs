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
        public int? ParentCommentId { get; set; }

        public int PostId { get; set; }

        public string Content { get; set; } = null!;



        //Navigation Properties
        public Account Author { get; set; } = null!;
        public Post Post { get; set; } = null!;
        public Comment ParentComment { get; set; } = null!;
        public ICollection<Comment> Replies { get; set; } = null!;
        public ICollection<CommentReaction> Reactions { get; set; } = null!;
    }
}
