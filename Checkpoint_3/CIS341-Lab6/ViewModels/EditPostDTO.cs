using CIS341_Lab6.Models;
using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.ViewModels
{
    public class EditPostDTO
    {
        public int PostId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Title")]
        public string? Title { get; set; }

        [Required]
        [StringLength(10000)]
        [Display(Name = "Content")]
        public string? Content { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

      

    }
}


