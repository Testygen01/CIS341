using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab6.Controllers
{
    public class BlogPostController : Controller
    {
        // GET: BlogPostController
        public ActionResult Index()
        {
            return View();
        }

        // GET: BlogPostController/Details/5
        public ActionResult Details(int id)
        {
            PostDTO postDTO = new PostDTO
            {
                Title = "A Recent Blog Post Title",
                Author = "John Doe",
                Date = DateTime.Now,
                Content = "Lorem ipsum dolor sit amet, " +
                "consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." +
                " Aliquet risus feugiat in ante metus dictum at tempor commodo. Nullam ac tortor vitae purus faucibus ornare " +
                "suspendisse. Laoreet non curabitur gravida arcu ac tortor dignissim convallis aenean. Enim neque volutpat ac tincidunt " +
                "vitae semper quis lectus nulla. Elit eget gravida cum sociis natoque penatibus et magnis. Non enim praesent elementum" +
                " facilisis leo vel fringilla est. At risus viverra adipiscing at in. Risus quis varius quam quisque id diam vel quam " +
                "elementum. Dictum non consectetur a erat nam at. Ultricies mi quis hendrerit dolor magna. Turpis egestas pretium aenean" +
                " pharetra magna. Proin nibh nisl condimentum id venenatis a condimentum vitae sapien. Magnis dis parturient montes " +
                "nascetur ridiculus mus mauris vitae ultricies. Quis ipsum suspendisse ultrices gravida dictum fusce ut.\r\n\r\nOrci" +
                " porta non pulvinar neque laoreet suspendisse interdum consectetur. At tellus at urna condimentum mattis pellentesque" +
                " id nibh tortor. Libero id faucibus nisl tincidunt eget nullam non nisi. Leo a diam sollicitudin tempor id eu nisl. " + "Lorem ipsum dolor sit amet, consectetur adipiscing elit, " +
                "sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Placerat in egestas erat imperdiet sed euismod nisi porta. Vitae tempus quam pellentesque nec." +
                " Tristique senectus et netus et malesuada fames ac. Mattis rhoncus urna neque viverra justo nec ultrices. Vulputate ut pharetra sit amet aliquam id diam maecenas " +
                "ultricies. Pulvinar neque laoreet suspendisse interdum consectetur. Egestas erat imperdiet sed euismod nisi porta lorem mollis aliquam. Molestie ac feugiat " +
                "sed lectus vestibulum mattis ullamcorper velit. Nulla porttitor massa id neque aliquam vestibulum morbi. Lobortis elementum nibh tellus molestie nunc non " +
                "blandit massa enim. Iaculis urna id volutpat lacus laoreet non. Sed tempus urna et pharetra pharetra massa massa ultricies. Iaculis at erat pellentesque " +
                "adipiscing commodo elit at imperdiet dui. Ac auctor augue mauris augue neque gravida in. Eu facilisis sed odio morbi quis commodo. " +
                "Adipiscing commodo elit at imperdiet dui. Duis at consectetur lorem donec massa.",
                CommentCount = 2,
                ReactionCount = 10
            };

            var commentsDTO = new List<CommentDTO>()
            {
                new CommentDTO
                {
                    Author = "Drafong2626",
                    Content = " Is this the right way to implement DTO? This seems to lack strong typing",
                    ReactionCount = 5
                },
                new CommentDTO
                {
                    Author = "Jerel123",
                    Content = "The project is slowly taking shape",
                    ReactionCount = 2
                },
            };
            ReactionDTO reactionDTO = new ReactionDTO
            {
                LikeCount = 8,
                DislikeCount = 2
            };

            //Passing each DTO to the view using ViewData Dictionary
            ViewData["Post"] = postDTO;
            ViewData["Comments"] = commentsDTO;
            ViewData["Reactions"] = reactionDTO;

            return View();
        }

        // GET: BlogPostController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: BlogPostController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: BlogPostController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BlogPostController/Edit/5
        [HttpPost]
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
        public ActionResult Delete(int id)
        {
            return PartialView("_Delete", id);
        }

        // POST: BlogPostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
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
    }
}
