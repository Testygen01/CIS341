using System.ComponentModel.DataAnnotations.Schema;

namespace CIS341_Lab6.Models
{
    public class PostReaction
    {
        //Pk
        public int PostReactionId { get; set; }

        //Foreign Keys
        public int AccountId { get; set; }

        public int PostId { get; set; }

        //Navigation Properties
        public ReactionType Type { get; set; }
        public Account Account { get; set; } = null!;
        public Post Post { get; set; } = null!;
    }
}
