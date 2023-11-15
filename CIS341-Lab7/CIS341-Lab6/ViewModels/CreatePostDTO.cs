using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.ViewModels
{
    public class CreatePostDTO
    {
        public int postId {  get; set; }
        public int AccountId { get; set; }

        [Required]
        [StringLength(50)]
        public string? Title { get; set; }

        [Required]
        [StringLength(5000)]
        public string? Content { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Date {  get; set; }
        
    }
}
