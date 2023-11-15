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

        //FK for Account
        public int? AccountId { get; set; } 
        public Account? Account { get; set; }
       
        //FK for Post
        public int? PostId { get; set; }
        public Post? Post { get; set; }

        //FK for Comment
        public int? CommentId { get; set; } //FK
        public Comment? Comment { get; set; } //One Reaction to One Comment
    }
}
