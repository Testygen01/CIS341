namespace CIS341_Lab6.ViewModels
{
    public class PostDTO
    {
        public string? Title { get; set; }
        public string? Author { get; set; }
        public DateTime? Date { get; set; }   
        public string? Content { get; set; }
        public int? CommentCount { get; set; }
        public int? ReactionCount { get; set; }
    }
}
