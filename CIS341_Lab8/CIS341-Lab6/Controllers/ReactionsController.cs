using Microsoft.AspNetCore.Mvc;

namespace CIS341_Lab6.Controllers
{
    public class ReactionsController : Controller
    {
        //POST: Reactions/AddReaction
        [HttpPost]
        public IActionResult AddReaction(int Id, string entityType, string reactionType)
        {
            return Ok();
        }

        //GET: Reactions/GetReactionCount
        [HttpGet]
        public IActionResult GetReactionsCount(int Id, string itemType)
        {
            return Ok();
        }
    }
}
