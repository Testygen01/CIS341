using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public enum ReactionType
    {
        Like,
        Dislike
    }
    public class Reaction
    {
        public int ReactionId { get; set; } //PK

        [Required]
        [EnumDataType(typeof(ReactionType))]
        public ReactionType Type { get; set;}

        public int? PostId { get; set; } //FK
        public Post? Post { get; set; } //Navigation property

        public int? CommentId { get; set; } //FK
        public Comment? Comment { get; set; } //Navigation property
    }
}
