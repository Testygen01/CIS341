using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.ViewModels
{
    public class PostDetailsDTO
    {
        public string postId {  get; set; }
        public string PostTitle { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public DateTime DatePublished { get; set; }
        public List<CommentDTO> Comments { get; set; }
        public int LikeCount { get; set; }
        public int DislikeCount { get; set; }
    }
}
