using System.ComponentModel.DataAnnotations;

namespace CIS341_Lab6.Models
{
    public class Post
    {
        public int PostId { get; set; } //PK

        [Required]
        [StringLength(50)]
        [Display(Name = "Title")]
        public string? Title { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(10000)]
        [Display(Name = "Content")]
        public string? Content { get; set; }

        //FK
        public int AccountId { get; set; }
       

        //Navigation Properties
        public Account Account { get; set; } = null!;
        public ICollection<Comment> Comments { get; set; } = null!;
        public ICollection<PostReaction> Reactions { get; set; } = null!;
    }
}
