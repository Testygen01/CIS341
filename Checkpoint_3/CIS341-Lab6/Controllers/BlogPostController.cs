using CIS341_Lab6.Data;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CIS341_Lab6.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using CIS341_Lab6.Areas.Identity.Data;
using System.Security.Claims;

namespace CIS341_Lab6.Controllers
{
    public class BlogPostController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<AuthUser> _userManager;
        public BlogPostController(BlogDbContext context, UserManager<AuthUser> userManager)
        {
            _context = context;
            _userManager = userManager;
            try
            {
                _context.Posts.Any();
            } catch (Exception ex)
            {
                Debug.WriteLine(ex);
                _context.Database.Migrate();
            }
        }

        /// <summary>
        /// Shows one blog content and comments
        /// </summary>
        /// <param name="postId"></param>
        /// <returns></returns>
        // GET: BlogPostController/Details/5
        [HttpGet("Blog/{id?}")]
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? postId, CommentDTO comment)
        {
            if (postId == null || _context.Posts == null)
            {
                return NotFound();
            }
            var post = await _context.Posts
                .Include(p => p.Account)
                .Include(p => p.Comments).ThenInclude(c => c.Author)
                .Include(p => p.Comments).ThenInclude(c => c.Reactions)
                .Include(p => p.Reactions)
                .FirstOrDefaultAsync(m => m.PostId == postId);

            if (post == null)
            {
                return NotFound();
            }

            return View(post);


        }
        /// <summary>
        /// Create a post 
        /// </summary>
        /// <returns></returns>
        // GET: BlogPostController/Create
        [Authorize(Roles = "Admin")]
        [HttpGet("Blog/Create")]
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Set<Account>(), "AccountId", "Name");
            return View();
        }

        /// <summary>
        /// Retrieves the current user'e email from Identity
        /// Match the current user's email with an account in BlogDBContext
        /// </summary>
        /// <param name="createPost"></param>
        /// <returns></returns>
        // POST: BlogPostController/Create
        [HttpPost("Blog/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PostId,Title,Content,Date")] CreatePostDTO createPost)
        {
            if (ModelState.IsValid)
            {
                //Get email of the currently logged-in user
                var userEmail = User.FindFirstValue(ClaimTypes.Email);

                //Find the account in the BlogDbContext that matches the email
                var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == userEmail);

                //Check if account exists
                if (account == null)
                {
                    return Unauthorized();
                }

                Post create = new()
                {
                    Title = createPost.Title,
                    AccountId = account.AccountId,
                    Date = createPost.Date,
                    Content = createPost.Content
                };

                _context.Add(create);
                await _context.SaveChangesAsync();
                return RedirectToPage("/Index");
            }

            return View(createPost);
        }

        /// <summary>
        /// GET method that handles logic to display the edit form
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: BlogPostController/Edit/5
        [HttpGet("Blog/Edit")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Account)
                .FirstOrDefaultAsync(m => m.PostId == id);

            if (post == null)
            {
                return NotFound();
            }

            //check if the currently logged-in user is the author of the post
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (post.Account.Email != userEmail)
            {
                //if not, deny access
                TempData["Error"] = "You are not authorized to edit this post.";
                return RedirectToAction("Details", new { postId = id });
            }

            var editPostDto = new EditPostDTO
            {
                PostId = post.PostId,
                Title = post.Title,
                Content = post.Content,
                Date = post.Date
            };

            return View(editPostDto);
        }

        /// <summary>
        /// Logic that handles form submission and edits the post
        /// </summary>
        /// <param name="editPost"></param>
        /// <returns></returns>
        // POST: BlogPostController/Edit/5
        [HttpPost("Blog/Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PostId,Title,Content")] EditPostDTO editPost)
        {
            if (id != editPost.PostId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                //fecth the post to be edited along with associated account
                var post = await _context.Posts
                    .Include(p => p.Account)
                    .FirstOrDefaultAsync(m => m.PostId == id);

                //Are there any post?
                if (post == null)
                {
                    TempData["Error"] = "Post not found.";
                    return RedirectToPage("/Index");
                }

                //check the currently logged-in user is the author.
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                if (post.Account.Email != userEmail)
                {
                    TempData["Error"] = "You are not authorized to edit this post.";
                    return RedirectToAction("Details", new { postId = id });
                }

                //Update the post
                post.Title = editPost.Title;
                post.Content = editPost.Content;
                post.Date = DateTime.Now;

                //Update the db
                try
                {
                    _context.Update(post);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Post edited successfully.";
                    return RedirectToAction("Details", new { postId = post.PostId });
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PostExists(id))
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
            return View(editPost);
        }

        /// <summary>
        /// Returns a view for Delete confirmation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: BlogPostController/Delete/5
        [HttpGet("Blog/Delete")]
        public async Task<IActionResult> DeleteConfirmation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Account)
                .FirstOrDefaultAsync(m => m.PostId == id);

            if (post == null || post.Account == null)
            {
                return NotFound();
            }
            
            //check if the current user is the author of the post
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if(post.Account.Email != userEmail)
            {
                TempData["Error"] = "You are not authorized to delete this post.";
                return RedirectToAction("Details", new { postId = id });
            }

            return View("DeleteConfirmation", post);
        }

        /// <summary>
        /// Only authorized user can delete the post
        /// Logic to delete a post created by the currently logged-in user
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // POST: BlogPostController/Delete/5
        [HttpPost("Blog/Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts
                .Include(p => p.Account)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(m => m.PostId == id);

            if (post == null || post.Account == null)
            {
                TempData["Error"] = "Post not found.";
                return RedirectToPage("/Index");
            }
            
            //check if the current user is the author of the post
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if(post.Account.Email !=  userEmail)
            {
                //if user is not the author, deny deletion
                TempData["Error"] = "You are not authorized to delete this post.";
                return RedirectToAction("Details", new {postId = id });
            }

            //check if the post has any comments
            if (post.Comments != null && post.Comments.Any())
            {
                //Cannot delete post with comments
                TempData["Error"] = "Cannot delete posts with comments.";
                return RedirectToAction("Details", "BlogPost", new { postId = id });
            }

            //Delete the post
            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Post deleted successfully.";
            return RedirectToPage("/Index");
        }

        private bool PostExists(int id)
        {
            return _context.Posts.Any(e => e.PostId == id);
        }
    }
}
