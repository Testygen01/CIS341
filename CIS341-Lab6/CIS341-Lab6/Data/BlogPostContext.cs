
using CIS341_Lab6.Models;
using Microsoft.EntityFrameworkCore;
namespace CIS341_Lab6.Data
{
    public class BlogPostContext : DbContext
    {
        public BlogPostContext(DbContextOptions<BlogPostContext> options) : base(options) 
        {
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Reaction> Reactions { get; set; }
        public DbSet<Account> Account { get; set; }
    }
}
