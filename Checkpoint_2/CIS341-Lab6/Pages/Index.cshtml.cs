using CIS341_Lab6.Data;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Pages
{
    [AllowAnonymous]
    public class IndexModel : PageModel
    {
        private readonly BlogDbContext _context;
        public HomePageDTO? ViewModel { get; set; }
        public IndexModel(BlogDbContext context)
        {
            _context = context;
        }
        public async Task OnGetAsync()
        {
            ViewModel = new HomePageDTO
            {
                BlogPosts = await _context.Posts
                            .Include(p => p.Comments)
                            .Include(p => p.Reactions)
                            .OrderByDescending(p => p.Date)
                            .ToListAsync()
            };
        }
    }
}
