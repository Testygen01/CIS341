using CIS341_Lab6.Models;

namespace CIS341_Lab6.ViewModels
{
    public class PostDetailsDTO
    {
        //public int PostId { get; set; }
        public string? Title { get; set; }
        public DateTime Date { get; set; }
        public string? Content { get; set; }
        public Account AuthorName { get; set; } 

        //Total count of comments on the post
        public int CommentsCount { get; set; }

        //Reaction counts for the post
        public ReactionCountDTO PostReactionCounts { get; set; } = null!;

        //Comments on the post
        public List<CommentDTO> PostComments { get; set; } = null!;
    }
}
