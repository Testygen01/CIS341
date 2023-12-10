using CIS341_Lab6.Data;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CIS341_Lab6.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace CIS341_Lab6.Controllers
{
    public class BlogPostController : Controller
    {
        private readonly BlogDbContext _context;
        public BlogPostController(BlogDbContext context)
        {
            _context = context;
            try
            {
                _context.Posts.Any();
            } catch(Exception ex)
            {
                Debug.WriteLine(ex);
                _context.Database.Migrate();
            }
        }

        // GET: BlogPostController
        public ActionResult Index()
        {
            return View();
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
        [HttpGet("Blog/Create")]
        public IActionResult Create()
        {
            ViewData["AccountId"] = new SelectList(_context.Set<Account>(), "AccountId", "Name");
            return View();
        }

        // POST: BlogPostController/Create
        [HttpPost("Blog/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PostId,AccountId,Title,Content,Date")] CreatePostDTO createPost)
        {
            if (ModelState.IsValid)
            {
                Post create = new();
                create.Title = createPost.Title;
                create.AccountId = createPost.AccountId;
                create.Date = createPost.Date;
                create.Content = createPost.Content;
                _context.Add(create);
                await _context.SaveChangesAsync();
                return RedirectToPage("/Index");
            }
            ViewData["AccountId"] = new SelectList(_context.Set<Account>(), "AccountId", "Name", createPost.AccountId);
            return View(createPost);
        }

        // GET: BlogPostController/Edit/5
        [HttpGet("Blog/Edit")]
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BlogPostController/Edit/5
        [HttpPost("Blog/Edit")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: BlogPostController/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Posts == null)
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

            return View(post);
        }

        // POST: BlogPostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (_context.Posts == null)
            {
                return Problem("Entity set 'BlogDbContext.Post'  is null.");
            }
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PostExists(int id)
        {
            return (_context.Posts?.Any(e => e.PostId == id)).GetValueOrDefault();
        }
    }
}
