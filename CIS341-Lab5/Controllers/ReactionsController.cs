using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab5.Controllers
{
    public class ReactionsController : Controller
    {
        public IActionResult ReactToPost(int Id)
        {
            return RedirectToAction("Details", "Blog");
        }

        public IActionResult ReactToComment(int Id)
        {
            return RedirectToAction("Details", "Blog");
        }
    }
}
