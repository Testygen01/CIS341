using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Comment
    {
        public int CommentId { get; set; } //PK

        [Required]
        [DataType(DataType.MultilineText)]
        [StringLength(500, ErrorMessage = "Comment must not exceed 500 characters")]
        [Display(Name = "Comment")]
        public string Content { get; set; }

        //FK for Account
        public int? AccountId { get; set; }
        public Account Author { get; set; }

        //FK for Post
        public int? PostId { get; set; }
        public Post? post { get; set; }

        //Self-referencing for replies
        public int? ParentCommentId { get; set; }
        public Comment ParentComment { get; set; }
        public ICollection<Comment>? Replies {  get; set; } //One Comment to Many Replies (ChildrenComments)
        public ICollection<Reaction>? Reactions { get; set;} //One Comment to Many Reactions
        public int LikeCount => Reactions?.Count(r => r.Type == ReactionType.Like) ?? 0;
        public int DislikeCount => Reactions?.Count(r => r.Type == ReactionType.Dislike) ?? 0;
    }
}
