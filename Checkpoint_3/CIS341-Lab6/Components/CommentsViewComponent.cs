using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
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
                                .Where(c => c.PostId == postId && c.ParentCommentId == null)
                                .Include(c => c.Replies)
                                .ToListAsync();

            foreach (var comment in comments)
            {
                //If Replies is null, initialize it
                if(comment.Replies == null)
                {
                    comment.Replies ??= new List<Comment>();
                }
            }

            ViewBag.PostId = postId;
            return View(comments);
        }
    }
}
