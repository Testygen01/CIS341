using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab6.Controllers
{
    public class CommentsController : Controller
    {

        // GET: CommentsController/Create
        public ActionResult Create(int blogPostId)
        {
            return PartialView("_CreateComment", blogPostId);
        }

        // POST: CommentsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(int blogPostId, IFormCollection collection)
        {
            try
            {
                return RedirectToAction("Details", "BlogPost");
            }
            catch
            {
                return PartialView("_CreateComment", blogPostId);
            }
        }

        // GET: CommentsController/Edit/5
        public ActionResult Edit(int id)
        {
            return PartialView("_EditComment", id);
        }

        // POST: CommentsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction("Details", "BlogPost");
            }
            catch
            {
                return PartialView("_EditComment", id);
            }
        }

        // GET: CommentsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CommentsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction("Details", "BlogPost");
            }
            catch
            {
                return PartialView("Details", "BlogPost");
            }
        }

        // POST: CommentsController/Reply
        [HttpPost]
        public IActionResult Reply(int id)
        {
            return RedirectToAction("Details", "BlogPost");
        }
    }
}
