using CIS341_Lab6.Areas.Identity.Data;
using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace CIS341_Lab6.Controllers
{
    public class CommentsController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly ILogger<CommentsController> _logger;
        private readonly UserManager<AuthUser> _userManager;

        public CommentsController(BlogDbContext context, ILogger<CommentsController> logger, UserManager<AuthUser> userManager)
        {
            _context = context;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: CommentsController/Create
        [HttpGet]
        public ActionResult Create(int blogPostId)
        {
            ViewBag.blogPostId = blogPostId;
            return View();
        }

        /// <summary>
        /// Create comment logic
        /// will be fully implemented in future commit
        /// </summary>
        /// <param name="blogPostId"></param>
        /// <param name="commentDTO"></param>
        /// <returns></returns>
        // POST: CommentsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int blogPostId, [Bind("CommentId, AccountId, PostId, Content")] CreateCommentDTO commentDTO)
        {
           
            
            
            if (!ModelState.IsValid)
            {
            
                return RedirectToAction("Details", "BlogPost");
            }
            var user = await _userManager.GetUserAsync(User);
            if(user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == user.Email);  
            
            if (account == null)
            {
                return NotFound();
            }

            var comment = new Comment
            {
                Content = commentDTO.Content,
                AccountId = account.AccountId,
                PostId = blogPostId
            };
            
            try
            {
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
            }catch (Exception ex)
            {
                _logger.LogError(ex, "Error Saving Comment");
            }
            

            return RedirectToAction("Details", "BlogPost", new {postId = blogPostId});

        }

        // GET: CommentsController/Edit/5
        /// <summary>
        /// Show Edit form pre-populated with comment data
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Comment/Edit")]
        public async Task<ActionResult> Edit(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return View(comment);
        }

        /// <summary>
        /// Process the form submission
        /// </summary>
        /// <param name="id"></param>
        /// <param name="collection"></param>
        /// <returns></returns>
        // POST: CommentsController/Edit/5
        [HttpPost("Comment/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, [Bind("CommentId,Content,ParentCommentId")] Comment comment)
        {
            if (id != comment.CommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(comment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
                return RedirectToAction("Details", "BlogPost", new { postId = comment.PostId });
            }
            return View(comment);
        }

        /// <summary>
        /// Delete comment
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: CommentsController/Delete/5
        [HttpGet("Comment/Delete")]
        public async Task<ActionResult> Delete(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return View(comment);
        }

        /// <summary>
        /// Delete confirmation
        /// </summary>
        /// <param name="id"></param>
        /// <param name="collection"></param>
        /// <returns></returns>
        // POST: CommentsController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment != null)
            {
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Details", "BlogPost", new {postId = comment?.PostId});
        }

        // POST: CommentsController/Reply
        [HttpPost]
        public IActionResult Reply(int id)
        {
            return RedirectToAction("Details", "BlogPost");
        }
    }
}

