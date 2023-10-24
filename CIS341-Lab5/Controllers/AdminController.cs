using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab5.Controllers
{
    public class AdminController : Controller
    {
        //
        //GET: Admin/Index
        public IActionResult Dashboard()
        {
            //Maybe a list of recent comments
            return View("Index");
        }

        //List all the members of the blog
        public IActionResult ManageUsers()
        {
            return View();
        }

        //Show Comments and Delete inappropriate ones
        public IActionResult ModerateComments()
        {
            return View();
        }

        //Block a specific user based on the ID
        //Maybe redirect to the ManageUsers' page
        public IActionResult BlockUser(int id)
        {
            return View();
        }
    }
}
