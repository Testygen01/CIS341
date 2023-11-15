using CIS341_Lab6.Models;
using Microsoft.EntityFrameworkCore;

namespace CIS341_Lab6.Data
{
    public class DbInitializer
    {
        public static void Initialize(BlogPostContext context)
        {
            context.Database.Migrate();

            var accounts = new Account[]
            {
                new Account
                {
                    Name = "John Doe",
                    Email = "john@Doe.com"

                }
            };
            //Check if an account already exists
            if(context.Account.Any())
            {
                return;
            }
            //Add to DbSet
            foreach(var account in accounts)
            {
                context.Account.Add(account);
            }
            context.SaveChanges();

            //Check if db is already seeded
            if (context.Posts.Any())
            {
                return;
            }

            //Seed data to Post
            var posts = new Post[]
            {
                new Post
                {
                    Title = "First Post",
                    Author = accounts[0],
                    Date = DateTime.Now,
                    Content = "The is the Content of my First Post"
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
