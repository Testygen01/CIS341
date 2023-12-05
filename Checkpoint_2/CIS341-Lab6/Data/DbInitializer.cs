using Microsoft.EntityFrameworkCore;
using CIS341_Lab6.Models;
using Microsoft.Identity.Client;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CIS341_Lab6.Data
{
    public static class DbInitializer
    {
        public static void Initialize(BlogDbContext context)
        {
            //Ensure DB is created and apply pending migrations
            context.Database.Migrate();

            if (context.Accounts.Any())
            {
                return;
            }

            //Account Entity Instances
            var accounts = new Account[]
                {
                    new Account
                    {
                    Name = "Test",
                    Email = "Test@example.com"
                    },
                    new Account
                    {
                    Name = "Test2",
                    Email = "Test2@example.com"
                    }
                };
            foreach (var account in accounts)
            {
                context.Accounts.Add(account);
            }
            context.SaveChanges();


            if (context.Posts.Any())
            {
                return;
            }

            //Post entity instances
            var posts = new Post[]
              {
                    new Post
                   {
                    Title = "First Post",
                    Content = "Content of the first post",
                    Date = DateTime.Now,
                    Account = accounts[0]
                    },
                    new Post
                    {
                    Title = "Second Post",
                    Content = "Content of the second post",
                    Date = DateTime.Now,
                    Account = accounts[1]
                    }
              };
            foreach (var post in posts)
            {
                context.Posts.Add(post);
            }
            context.SaveChanges();
        }
    }
}
    

