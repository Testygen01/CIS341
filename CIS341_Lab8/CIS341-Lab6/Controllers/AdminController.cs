using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Controllers
{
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

        // GET: Admin/Create
        [HttpGet("Admin/Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Admin/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AccountId,Name,Email")] AccountDTO account)
        {
            if (ModelState.IsValid)
            {
                _context.Add(new Account()
                {
                    Name = account.Name,
                    Email = account.Email
                });
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(account);
        }

        // GET: Admin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Accounts == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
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
