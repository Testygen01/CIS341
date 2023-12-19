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
    /// <summary>
    /// Controller for managing blog posts.
    /// </summary>
    public class BlogPostController : Controller
    {
        /// <value>
        /// The database context used for the web blog CRUD operations.
        /// </value>
        private readonly BlogDbContext _context;

        /// <value>
        /// The user manager for handling authentication and authorization.
        /// </value>
        private readonly UserManager<AuthUser> _userManager;

        /// <summary>
        /// Initializes a new instance of the <see cref="BlogPostController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="userManager">The user manager.</param>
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
        /// Shows one blog content and comments.
        /// </summary>
        /// <param name="postId">The ID of the blog post.</param>
        /// <param name="comment">The comment DTO.</param>
        /// <returns>A view of the blog post with its comments.</returns>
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
        /// Creates a new blog post.
        /// </summary>
        /// <returns>A view for creating a blog post.</returns>
        [Authorize(Roles = "Admin")]
        [HttpGet("Blog/Create")]
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Set<Account>(), "AccountId", "Name");
            return View();
        }

        /// <summary>
        /// Processes the creation of a new blog post.
        /// </summary>
        /// <param name="createPost">The blog post data to be created.</param>
        /// <returns>A redirection to the index page after successful creation or returns back to the create view on failure.</returns>
        [Authorize(Roles = "Admin")]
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

                //Check if account exists, if not and user is Admin, create a temporary account
                if (account == null)
                {
                    if (User.IsInRole("Admin"))
                    {
                        account = new Account
                        {
                            Email = userEmail,
                            Name = "Admin"
                        };
                        _context.Accounts.Add(account);
                        await _context.SaveChangesAsync();
                    }
                    else
                    {
                        return Unauthorized();
                    }  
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
        /// Displays a view to edit an existing blog post.
        /// </summary>
        /// <param name="id">The ID of the blog post to edit.</param>
        /// <returns>A view to edit the blog post.</returns>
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
        /// Processes the editing of an existing blog post.
        /// </summary>
        /// <param name="id">The ID of the blog post to edit.</param>
        /// <param name="editPost">The updated blog post data.</param>
        /// <returns>A redirection to the details page of the post after successful editing or returns back to the edit view on failure.</returns>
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
        /// Displays a confirmation view for deleting a blog post.
        /// </summary>
        /// <param name="id">The ID of the blog post to be deleted.</param>
        /// <returns>A view asking for confirmation to delete the blog post.</returns>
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
        /// Processes the deletion of a blog post.
        /// </summary>
        /// <param name="id">The ID of the blog post to be deleted.</param>
        /// <returns>A redirection to the index page after successful deletion.</returns>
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

        /// <summary>
        /// Checks if a post exists in the database.
        /// </summary>
        /// <param name="id">The ID of the blog post to check.</param>
        /// <returns>True if the post exists, false otherwise.</returns>
        private bool PostExists(int id)
        {
            return _context.Posts.Any(e => e.PostId == id);
        }
    }
}
