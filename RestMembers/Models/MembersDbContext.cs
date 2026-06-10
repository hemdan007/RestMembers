using Microsoft.EntityFrameworkCore;
namespace RestMembers.Models
{
    public class MembersDbContext : DbContext
    {
        //constructor that takes DbContextOptions (database settings) through D.I and passes it to the base DbContext constructor, EF can connect to the database.
        public MembersDbContext(DbContextOptions options) : base(options)
        {
        }

        //DbSet property (built-in) represents a table in the database and allows CRUD operations on that table.
        public DbSet<Member> Members { get; set; }
    }
}