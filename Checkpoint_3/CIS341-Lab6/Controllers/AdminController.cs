using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly BlogDbContext _context;

        public AdminController(BlogDbContext context)
        {
            _context = context;
        }

        //GET: Accounts
        [HttpGet("Admin")]
        public async Task<IActionResult> Index()
        {
            return _context.Accounts != null ?
                View(await _context.Accounts.ToListAsync()) :
                Problem("Entity set 'BlogDbContext.Accounts' is null."); ;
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
        [HttpGet("Admin/Moderate")]
        public async Task<IActionResult> ModerateComments()
        {
            var comments = await _context.Comments
                .Include(c => c.Post).ToListAsync();
            return View(comments);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AccountId,Name,Email")] Account account)
        {
            if (id != account.AccountId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(account.AccountId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToPage("/");
            }
            return View(account);
        }

        // GET: Acdmin/Delete/5
        public async Task<IActionResult> Delete(int? id)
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

        // POST: Admin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Accounts == null)
            {
                return Problem("Entity set 'BlogContext.Accounts'  is null.");
            }
            var account = await _context.Accounts.FindAsync(id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    //POST: Admin/BanUser
    [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BanUser(int Id)
        {
            return RedirectToAction("Index");
        }



        //POST: Admin/ApproveComment
        [HttpPost]
        public IActionResult ApproveComment(int Id)
        {
            return RedirectToAction("Index");
        }

        private bool AccountExists(int accountId)
        {
            return (_context.Accounts?.Any(e => e.AccountId == accountId)).GetValueOrDefault();
        }
    }

}
