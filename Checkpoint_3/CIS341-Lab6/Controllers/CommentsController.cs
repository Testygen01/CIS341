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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="blogPostId"></param>
        /// <param name="commentDTO"></param>
        /// <returns></returns>
        // POST: CommentsController/Create
        [HttpPost("Comment/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCommentDTO commentDTO)
        {

            if (!ModelState.IsValid)
            {

                return RedirectToAction("Details", "BlogPost", new { Id = commentDTO.PostId });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            //var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == user.Email);
            if (account == null)
            {
                return NotFound();
            }

            var comment = new Comment
            {
                Content = commentDTO.Content,
                AccountId = account.AccountId,
                PostId = commentDTO.PostId,
                ParentCommentId = commentDTO.ParentCommentId
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "BlogPost", new { postId = commentDTO.PostId });

        }

        // GET: CommentsController/Edit/5
        /// <summary>
        /// Fetches the comment along with the author 
        /// and verifies if the logged in user is the author.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Comment/Edit")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var comment = await _context.Comments
                                        .Include(c => c.Author)
                                        .FirstOrDefaultAsync(c => c.CommentId == id);

            if (comment == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if(user?.Email != comment.Author.Email)
            {
                // The user is not the author of the comment
                return Unauthorized();
            }

            return View(comment);
        }

        /// <summary>
        /// Checks authorization again
        /// Process the comment update
        /// </summary>
        /// <param name="id"></param>
        /// <param name="collection"></param>
        /// <returns></returns>
        // POST: CommentsController/Edit/5
        [HttpPost("Comment/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CommentId,Content")] EditCommentDTO updatedcomment)
        {
            if (id != updatedcomment.CommentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
               //Fetch the comment to be edited along with the author
               var comment = await _context.Comments
                         .Include(c => c.Author)
                         .FirstOrDefaultAsync(c => c.CommentId == id);

                //Are there any comments?
                if (comment == null)
                {
                    return NotFound();
                }

                //check if logged-in user is the author
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                if (comment.Author.Email != userEmail)
                {
                    TempData["Error"] = "You are not authorized to edit this comment.";
                    return RedirectToAction("Details", "BlogPost", new { postId = id });
                }

                 //Update the comments
                 comment.Content = updatedcomment.Content;

                //update the db
                try
                {
                    _context.Update(comment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Details", "BlogPost", new { postId = comment.PostId });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommentExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

          // If model state is invalid, return view with the current editPostDto
           return View(updatedcomment);
        }

        /// <summary>
        /// Fetches comment with Author information
        /// Check that the currently logged-in user is the author
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Comment view</returns>
        // GET: CommentsController/Delete/5
        [HttpGet("Comment/Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                                        .Include(c => c.Author)
                                        .FirstOrDefaultAsync(c => c.CommentId == id);
            if (comment == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user?.Email != comment.Author.Email)
            {
                //The user is not the author of the comment
                return Unauthorized();
            }

            return View(comment);
        }

        /// <summary>
        /// Delete confirmation
        /// Can only delete comments that has no replies
        /// </summary>
        /// <param name="id"></param>
        /// <param name="collection"></param>
        /// <returns></returns>
        // POST: CommentsController/Delete/5
        [HttpPost("Comment/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comment = await _context.Comments
                                        .Include(c => c.Author)
                                        .Include(c => c.Replies)
                                        .FirstOrDefaultAsync (c => c.CommentId == id);

            if (comment == null)
            {
                return NotFound(); 
            }

             var user = await _userManager.GetUserAsync(User);
             if(user?.Email != comment.Author.Email)
                {
                    //User is not authorized
                    return Unauthorized();
                }

            if (comment.Replies != null && comment.Replies.Any())
            {
                TempData["Error"] = "Cannot delete a comment that has replies.";
                return RedirectToAction("Details", "BlogPost", new { postId = comment.PostId });
            }

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", "BlogPost", new { postId = comment.PostId });

        }

        private bool CommentExists(int id)
        {
            return _context.Comments.Any(e => e.CommentId == id);
        }
    }
}

