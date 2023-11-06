using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab6.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        //POST: Admin/BanUser
        [HttpPost]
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
    }
}
