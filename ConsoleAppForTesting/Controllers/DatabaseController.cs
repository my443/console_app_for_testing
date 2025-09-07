using ConsoleAppForTesting.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppForTesting.Controllers
{
    public class DatabaseController
    {
        public bool CreateDatabase(string databasePath)
        {
            using var db = new AppDbContext(databasePath);
            return db.Database.EnsureCreated();
        }
        public bool DeleteDatabase(string databasePath) {
            using var db = new AppDbContext(databasePath);
            return db.Database.EnsureDeleted();
        }
        public bool DatabaseExists(string databasePath) {
            return System.IO.File.Exists(databasePath);
        }

    }
}
