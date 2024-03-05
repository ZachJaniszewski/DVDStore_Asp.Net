using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utCustomer
    {

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, CustomerManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = CustomerManager.Insert("Joe", "Smith", 1, "345 James Drive", "Appleton", "WI", "24567", "567-980-6780", ref id, true);
            Assert.AreEqual(0, results);

        }

        [TestMethod]
        public void InsertTest2()
        {
            Customer customer = new Customer
            {
                FirstName = "Joe",
                LastName = "Smith",
                UserId = 1,
                Address = "345 James Drive",
                City = "Appleton",
                State = "WI",
                ZIP = "24567",
                Phone = "567-980-6780"
            };

            int results = CustomerManager.Insert(customer, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Customer customer = CustomerManager.LoadById(3);
            customer.FirstName = "Test";
            int results = CustomerManager.Update(customer, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = CustomerManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

    }
}
