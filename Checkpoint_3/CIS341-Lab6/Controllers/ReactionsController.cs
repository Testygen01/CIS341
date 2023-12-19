using CIS341_Lab6.Areas.Identity.Data;
using CIS341_Lab6.Data;
using CIS341_Lab6.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Controllers
{
    public class ReactionsController : Controller
    {
        private readonly BlogDbContext _context;
        private readonly UserManager<AuthUser> _userManager;

        public ReactionsController(BlogDbContext context, UserManager<AuthUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Adds or updates a reaction to a post or comment. If the user has already reacted, the existing reaction is updated.
        /// </summary>
        /// <param name="Id">The ID of the post or comment to react to.</param>
        /// <param name="entityType">The type of entity to react to ("Post" or "Comment").</param>
        /// <param name="reactionType">The type of reaction (Like or Dislike).</param>
        /// <returns>A redirection to the blog post details after processing the reaction.</returns>
        [Authorize]
        [HttpPost("Reactions/AddReaction")]
        public async Task<IActionResult> AddReaction(int Id, string entityType, ReactionType reactionType)
        {
            // Get the current user
            var userEmail = await _userManager.GetEmailAsync(await _userManager.GetUserAsync(User));

            //Get the corresponding Account
            var userAccount = await _context.Accounts.FirstOrDefaultAsync(a => a.Email == userEmail);
            if (userAccount == null)
            {
                return Unauthorized();
            }

            int accountId = userAccount.AccountId;

            if (entityType == "Post")
            {
                var existingReaction = await _context.PostReaction
                    .FirstOrDefaultAsync(r => r.PostId == Id && r.AccountId == accountId);

                if (existingReaction != null)
                {
                    //Update exisitng reaction
                    existingReaction.Type = reactionType;
                }
                else
                {
                    //Create new reaction
                    var reaction = new PostReaction
                    {
                        PostId = Id,
                        AccountId = accountId,
                        Type = reactionType
                    };
                    _context.PostReaction.Add(reaction);
                }
                await _context.SaveChangesAsync();
            }
            else if (entityType == "Comment")
            {
                var existingReaction = await _context.CommentsReaction
                    .FirstOrDefaultAsync(r => r.CommentId == Id && r.AccountId == accountId);

                if (existingReaction != null)
                {
                    existingReaction.Type = reactionType;
                }
                else
                {
                    var reaction = new CommentReaction
                    {
                        CommentId = Id,
                        AccountId = accountId,
                        Type = reactionType
                    };
                    _context.CommentsReaction.Add(reaction);
                }

                await _context.SaveChangesAsync();
            }

            //Had to manuallly set the postId because the add reaction for comments
            //was not redirecting to the correct postId
            int postId = 0;
            if (entityType == "Comment")
            {
                // Find the post associated with the comment
                var comment = await _context.Comments.FindAsync(Id);
                if (comment != null)
                {
                    postId = comment.PostId;
                }
            }
            else if (entityType == "Post")
            {
                postId = Id;
            }
          return RedirectToAction("Details", "BlogPost", new { postId } );
        }

        /// <summary>
        /// Retrieves the count of likes and dislikes for a specific post or comment.
        /// </summary>
        /// <param name="Id">The ID of the post or comment.</param>
        /// <param name="itemType">The type of item ("Post" or "Comment") for which to count reactions.</param>
        /// <returns>An Ok result with the counts of likes and dislikes, or NotFound if the item type is invalid.</returns>
        [HttpGet]
        public async Task<IActionResult> GetReactionsCount(int Id, string itemType)
        {
            if (itemType == "Post")
            {
                var likes = await _context.PostReaction
                    .CountAsync(r => r.PostId == Id && r.Type == ReactionType.Like);
                var dislikes = await _context.PostReaction
                    .CountAsync(r => r.PostId == Id && r.Type == ReactionType.Dislike);

                return Ok(new {Likes = likes, Dislikes = dislikes});
            }
            else if (itemType == "Comment")
            {
                var likes = await _context.CommentsReaction
                    .CountAsync(r => r.CommentId == Id && r.Type == ReactionType.Like);
                var dislikes = await _context.CommentsReaction
                    .CountAsync(r => r.CommentId == Id && r.Type == ReactionType.Dislike);

                return Ok(new { Likes = likes, Dislikes = dislikes });
            }

            return NotFound();
        }
    }
}
