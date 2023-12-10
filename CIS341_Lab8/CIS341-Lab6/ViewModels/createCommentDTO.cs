using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CIS341_Lab6.ViewModels
{
    public class CreateCommentDTO
    {
        public int CommentId { get; set; }
        
        public int AccountId { get; set; }

        public int PostId { get; set; }

        [Required]
        [StringLength(10000)]
        public string? Content { get; set; }

    }
}
