using CIS341_Lab6.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Views.Components
{
    public class CommentsViewComponent : ViewComponent
    {
        private readonly BlogDbContext _context;

        public CommentsViewComponent(BlogDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int postId)
        {
            var comments = await _context.Comments
                                .Where(c => c.PostId == postId)
                                .ToListAsync();
            return View(comments);
        }
    }
}
