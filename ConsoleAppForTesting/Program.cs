using ConsoleAppForTesting.Data;

namespace ConsoleAppForTesting
{
    class Program
    {
        static void Main(string[] args)
        {
            var dbPath = "c:\\temp\\myappdb.db";
            using var db = new AppDbContext(dbPath);


            Console.WriteLine("Execution complete!");
        }
    }
}

