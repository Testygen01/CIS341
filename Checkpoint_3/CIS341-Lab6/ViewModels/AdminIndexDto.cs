using CIS341_Lab6.Areas.Identity.Data;
using CIS341_Lab6.Models;

namespace CIS341_Lab6.ViewModels
{
    public class AdminIndexDto
    {
        public ICollection<Comment> Comments { get; set; }
        public ICollection<AuthUser>Members { get; set; }
    }
}
