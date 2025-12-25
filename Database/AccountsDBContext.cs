using AccountsAPI.Models.DAO;
using Microsoft.EntityFrameworkCore;

namespace AccountsAPI.Database
{
    public class AccountsDBContext : DbContext
    {
        public AccountsDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<Entry> Entries { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
