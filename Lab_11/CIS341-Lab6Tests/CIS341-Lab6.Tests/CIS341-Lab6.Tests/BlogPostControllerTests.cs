
using Xunit;
using System.Data.Common;
using System.Threading.Tasks;
using CIS341_Lab6.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.Data.Sqlite;
using CIS341_Lab6.Models;
using CIS341_Lab6.Controllers;
using Microsoft.AspNetCore.Mvc;
using CIS341_Lab6.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
// other necessary using directives

namespace CIS341_Lab6.Tests
{
    public class BlogPostControllerTests : IDisposable
    {
        //DB Connection
        private readonly DbConnection _connection;
        private readonly DbContextOptions<BlogDbContext> _contextOptions;
     

        public BlogPostControllerTests()
        {
            //Create and open a connection
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<BlogDbContext>()
                .UseSqlite(_connection)
                .Options;

            //Create the scehema and seed some data
            using var context = new BlogDbContext(_contextOptions);
            
            if (context.Database.EnsureCreated())
            {
                context.Accounts.AddRange(new Account
                {
                    AccountId = 1,
                    Name = "Test Account",
                    Email = "test@example.com"
                });

                context.Posts.AddRange(new Post
                {
                    PostId = 1,
                    AccountId = 1,
                    Title = "Post test",
                    Content = "Content test1",
                    Date = DateTime.Now
                });
                context.SaveChanges();
            } 
        }

        //DRY-ify the creation of the DbContext.
        BlogDbContext CreateContext() => new(_contextOptions);

        //Close database connetion.
        public void Dispose() => _connection?.Dispose();

        // Test for Index action
        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Arrange

            // Act

            // Assert
        }

        [Fact]
        public async void DetailsReturnsViewResultWithBlogPost()
        {
            // Arrange
            BlogDbContext context = CreateContext();
            var controller = new BlogPostController(context);

            // Act
            var result = await controller.Details(1, null!);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Post>(viewResult.Model);
            Assert.Equal(1, model.PostId);
        }

        //Feed two sets of input data -- both should take the "sad" path.
        [Theory]
        [InlineData(null)]
        [InlineData(999)]

        public async void DetailsReturnsNotFoundWithNullorInvalidID(int? id)
        {
            //Arrange
            BlogDbContext context = CreateContext();
            var controller = new BlogPostController(context);

            //Act
            var result = await controller.Details(id, null!);

            //Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreatePostRedirectsToIndexOnSuccess()
        {
            //Arrange
            var context = CreateContext();
            var controller = new BlogPostController(context);
            var newPost = new CreatePostDTO
            {
                postId = 2,
                Title = "New Test Post",
                Content = "New post to test the create action method",
                Date = DateTime.Now,
                AccountId = 1
            };

            //Act
            var result = await controller.Create(newPost);

            //Asert
            var redirectToPage = Assert.IsType<RedirectToPageResult>(result);
            Assert.Equal("/Index", redirectToPage.PageName);
        }

        [Fact]
        public async Task CreateReturnsSameViewWhenModelStateIsInvalid()
        {
            //Arrange
            var context = CreateContext();
            var controller = new BlogPostController(context);
            var newPost = new CreatePostDTO();
            controller.ModelState.AddModelError("Title", "Title is required.");


            //Act
            var result = await controller.Create(newPost);

            //Assert
            Assert.IsType<ViewResult>(result);
            var viewResult = (ViewResult)result;
            var accountId = (SelectList)viewResult.ViewData["AccountId"];
            Assert.NotNull(accountId);
        }

        // Tests for Edit (GET) action
        [Fact]
        public void EditGet_ValidId_ReturnsViewResult()
        {
            // Arrange

            // Act

            // Assert
        }

        [Fact]
        public void EditGet_InvalidId_ReturnsNotFoundResult()
        {
            // Arrange

            // Act

            // Assert
        }

        // Tests for Edit (POST) action
        [Fact]
        public void EditPost_SuccessfulEdit_ReturnsRedirectToActionResult()
        {
            // Arrange

            // Act

            // Assert
        }

        [Fact]
        public void EditPost_FailedEdit_ReturnsViewResultWithModel()
        {
            // Arrange

            // Act

            // Assert
        }

        // Tests for Delete (GET) action
        [Fact]
        public void DeleteGet_ValidId_ReturnsViewResult()
        {
            // Arrange

            // Act

            // Assert
        }

        [Fact]
        public void DeleteGet_InvalidId_ReturnsNotFoundResult()
        {
            // Arrange

            // Act

            // Assert
        }

        // Tests for Delete (POST) action
        [Fact]
        public void DeletePost_SuccessfulDeletion_ReturnsRedirectToActionResult()
        {
            // Arrange

            // Act

            // Assert
        }

        [Fact]
        public void DeletePost_FailedDeletion_ReturnsNotFoundResult()
        {
            // Arrange

            // Act

            // Assert
        }
    }
}
