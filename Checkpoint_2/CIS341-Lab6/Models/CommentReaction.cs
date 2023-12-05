using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CIS341_Lab6.Models
{ 

    public class CommentReaction
    {
        //PK
        public int CommentReactionId { get; set; }

        //Foreign Keys
        public int AccountId { get; set; }
        public int CommentId { get; set; }

        //Navigation Properties
        public ReactionType? Type { get; set; } = null!;
        public Account? Author { get; set; } = null!;
        public Comment? Comment { get; set; } = null;
    }
}
