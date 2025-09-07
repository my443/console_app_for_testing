using Microsoft.EntityFrameworkCore;
using ConsoleAppForTesting.Models;
using Microsoft.EntityFrameworkCore.Storage;

namespace ConsoleAppForTesting.Data
{
    public class AppDbContext : DbContext
    {
        public string databasePath;

        public AppDbContext(string dbPath)
        {
            databasePath = dbPath;
        }
        public DbSet<Today> Today { get; set; }
        public DbSet<TodayAction> Actions { get; set; }        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Use SQLite database named app.db in the local folder
            optionsBuilder.UseSqlite($"Data Source={databasePath}");
        }
    }
}
