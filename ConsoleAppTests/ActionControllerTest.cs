using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppTests
{
    [TestClass]
    public sealed class ActionControllerTest
    {
        [TestMethod]
        public void TestCreateAction()
        {
            //var actionController = new ConsoleAppForTesting.ActionController();
            //var result = actionController.NewAction(); 
            Assert.AreEqual(false, true);
        }

        [TestMethod]
        public void TestCreateActionDoesNotCreateWhenMissingData()
        {
            //var actionController = new ConsoleAppForTesting.ActionController();
            //var result = actionController.NewAction();
            string result = null;
            Assert.IsNotNull(result);
        }


        [TestMethod]
        public void TestRetrieveAction()
        {
            Assert.AreEqual(false, true);
        }

        [TestMethod]
        public void TestRetrieveActionThatDoesntExist()
        {
            Assert.AreEqual(false, true);
        }

        [TestMethod]
        public void TestUpdateAction()
        {
            Assert.AreEqual(false, true);
        }

        [TestMethod]
        public void TestUpdateActionThatDoesntExist()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestDeleteAction()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestDeleteActionThatDoesntExist()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestListAllActionsForDate()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestListAllActionsForDateWithNoActions()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestListAllActionsForDateWithInvalidDate()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestCreateDatabase()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestCreateDatabaseWhenDatabaseAlreadyExists()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestDeleteDatabase()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestDeleteDatabaseWhenDatabaseDoesntExist()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestConnectToDatabase()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestConnectToDatabaseWhenDatabaseDoesntExist()
        {
            Assert.AreEqual(false, true);
        }
        [TestMethod]
        public void TestFailureToConnectToDatabase()
        {
            Assert.AreEqual(false, true);
        }




    }
}
