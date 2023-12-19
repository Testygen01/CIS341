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
    /// <summary>
    /// Controller for managing blog comments.
    /// </summary>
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
        /// Creates a new comment for a blog post.
        /// </summary>
        /// <param name="commentDTO">The data transfer object containing comment details.</param>
        /// <returns>A redirection to the blog post details upon successful creation or back to the current view on failure.</returns>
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


        /// <summary>
        /// Displays a view for editing a comment.
        /// </summary>
        /// <param name="id">The ID of the comment to be edited.</param>
        /// <returns>A view for editing the comment if the user is authorized, otherwise a not found or unauthorized result.</returns>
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
        /// Processes the editing of a comment.
        /// </summary>
        /// <param name="id">The ID of the comment to be edited.</param>
        /// <param name="updatedComment">The updated comment data.</param>
        /// <returns>A redirection to the blog post details upon successful update or back to the edit view on failure.</returns>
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
        /// Displays a view for deleting a comment.
        /// </summary>
        /// <param name="id">The ID of the comment to be deleted.</param>
        /// <returns>A view for comment deletion confirmation if the user is authorized, otherwise a not found or unauthorized result.</returns>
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
        /// Processes the deletion of a comment.
        /// </summary>
        /// <param name="id">The ID of the comment to be deleted.</param>
        /// <returns>A redirection to the blog post details upon successful deletion or an appropriate error message on failure.</returns>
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

        /// <summary>
        /// Checks if a comment exists in the database.
        /// </summary>
        /// <param name="id">The ID of the comment to check.</param>
        /// <returns>True if the comment exists, false otherwise.</returns>
        private bool CommentExists(int id)
        {
            return _context.Comments.Any(e => e.CommentId == id);
        }
    }
}

