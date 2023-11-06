using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Post
    {
        public int PostId { get; set; } //PK

        [Required]
        [Display(Name = "Title")]
        public string? Title { get; set; }

        [Required]
        [Display(Name = "Author")]
        public string? Author { get; set; }

        [Required]
        [Display(Name ="Date Published")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Blog Content")]
        public string? Content { get; set; }

        //Navigation Properties
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Reaction>? Reactions { get; set; }
    }
}
