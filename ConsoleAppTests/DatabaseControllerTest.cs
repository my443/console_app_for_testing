using Microsoft.CodeCoverage.Core.Reports.Coverage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ConsoleAppForTesting.Controllers;

namespace ConsoleAppTests
{
    [TestClass]
    public class DatabaseControllerTest
    {
        [TestMethod]
        public void TestCreateDatabase()
        {
            var filePath = "c:\\temp\\myappdb_test0.db";

            var DatabaseController = new DatabaseController();
            var result = DatabaseController.CreateDatabase(filePath);            

            var fileExists = File.Exists(filePath);

            Assert.AreEqual(fileExists, true);

            DatabaseController.DeleteDatabase(filePath);
        }

        [TestMethod]
        public void TestDeleteDatabase()
        {
            var filePath = "c:\\temp\\myappdb_test1.db";

            var DatabaseController = new DatabaseController();
            DatabaseController.CreateDatabase(filePath);
            var result = DatabaseController.DeleteDatabase(filePath);

            var fileExists = File.Exists(filePath);

            Assert.AreEqual(fileExists, false);

            DatabaseController.DeleteDatabase(filePath);
        }
        [TestMethod]
        public void TestIfDatabaseExists_WhenNotThere()
        {
            var filePath = "c:\\temp\\myappdb_test2.db";
            var DatabaseController = new DatabaseController();
            var result = DatabaseController.DeleteDatabase(filePath);
            var fileExists = DatabaseController.DatabaseExists(filePath);
            Assert.AreEqual(fileExists, false);

            DatabaseController.DeleteDatabase(filePath);
        }

        [TestMethod]
        public void TestIfDatabaseExists_WhenThere()
        {
            var filePath = "c:\\temp\\myappdb_test3.db";
            var DatabaseController = new DatabaseController();

            DatabaseController.DeleteDatabase(filePath);
            var result = DatabaseController.CreateDatabase(filePath);

            var fileExists = DatabaseController.DatabaseExists(filePath);
            Assert.AreEqual(fileExists, true);

            DatabaseController.DeleteDatabase(filePath);
        }


    }
}
