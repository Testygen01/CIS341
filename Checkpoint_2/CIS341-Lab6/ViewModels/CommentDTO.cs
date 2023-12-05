using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.ViewModels
{
    public class CommentDTO
    {
        public int CommentId { get; set; }
        public string CommentAuthor { get; set; } = null!;

        [Required]
        public string Content { get; set; }

        //Nested replies to this comment
        public List<CommentDTO> Replies { get; set; } = null!;

        //Reaction count for the comment
        public ReactionCountDTO CommentReactionCounts { get; set; }

    }
}
