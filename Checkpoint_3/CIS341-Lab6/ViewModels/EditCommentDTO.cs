using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.ViewModels
{
    public class EditCommentDTO
    {

        public int CommentId { get; set; }

        [Required]
        [StringLength(10000)]
        [Display(Name = "Content")]
        public string? Content { get; set; }
    }
}
