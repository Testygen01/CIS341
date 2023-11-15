namespace CIS341_Lab6.ViewModels
{
    public class CommentDTO
    {
        public string? Author { get; set; }
        public string? Content { get; set; }
        public DateTime DateCommented { get; set; }
        public int? LikeCount { get; set; }
        public int DislikeCount { get; set; }
        public List<CommentDTO> Replies { get; set; }

        public CommentDTO()
        {
            Replies = new List<CommentDTO>();
        }
    }
}
