using CIS341_Lab6.Areas.Identity.Data;
using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<AuthUser> _userManager;

        public AdminController(BlogDbContext context, UserManager<AuthUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Gathers data for members and comments
        /// </summary>
        /// <returns></returns>
        //GET: Accounts
        [HttpGet("Admin")]
        public async Task<IActionResult> Index()
        {
            var adminDto = new AdminIndexDto
            {
                //Get the members and their comments
                Members = await _userManager.Users.ToListAsync(),
                Comments = await _context.Comments
                .Include(c => c.Post).ToListAsync()
            };

            return View(adminDto);
         
        }
        
        // GET: Accounts/Details/5
        [HttpGet("Admin/Details")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Accounts == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .FirstOrDefaultAsync(m => m.AccountId == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        /// <summary>
        /// List comments for moderation
        /// </summary>
        /// <returns></returns>
        // GET: Admin/ModerateComments
        [HttpGet("Admin/ModerateComments")]
        public async Task<IActionResult> ModerateComments()
        {
            var comments = await _context.Comments
                .Include(c => c.Post).ToListAsync();
            return View(comments);
        }

        /// <summary>
        /// List reactions for moderation
        /// </summary>
        /// <returns></returns>
        // GET: Admin/ModerateLikes
        [HttpGet("Admin/ModerateLikes")]
        public async Task<IActionResult> ModerateLikes()
        {
            var likes = await _context.PostReaction
                .Include(r => r.Post)
                .Include(r => r.Account)
                .ToListAsync();
            return View(likes);
        }


        /// <summary>
        /// For Admin to delete inappropriate comments
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Admin/DeleteComment")]
        public async Task<IActionResult> DeleteComment(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var comment = await _context.Comments
                .FirstOrDefaultAsync(m => m.CommentId == id);
            if (comment == null)
            {
                return NotFound();
            }

            return View(comment);
        }

        /// <summary>
        /// Logic for Admin to delete comments
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // GET: Admin/Edit/5
        [HttpPost]
        public async Task<IActionResult> DeleteCommentConfirmed(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            _context.Comments.Remove(comment);
           await _context.SaveChangesAsync();
           return RedirectToAction(nameof(ModerateComments));
       
        }

        private bool AccountExists(int accountId)
        {
            return (_context.Accounts?.Any(e => e.AccountId == accountId)).GetValueOrDefault();
        }
    }

}
