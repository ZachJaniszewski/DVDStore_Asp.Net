using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utCustomer
    {
        protected DVDCentralEntities dc;
        protected IDbContextTransaction transaction;


        [TestInitialize]
        public void Initialize()
        {
            dc = new DVDCentralEntities();
            transaction = dc.Database.BeginTransaction();
        }

        [TestCleanup]
        public void Cleanup()
        {
            transaction.Rollback();
            transaction.Dispose();
            dc = null;
        }


        [TestMethod]
        public void LoadTest()
        {

            Assert.AreEqual(3, dc.tblCustomers.Count());
        }

        [TestMethod]

        public void InsertTest()
        {


            //Make an entity
            tblCustomer entity = new tblCustomer();
            entity.FirstName = "Joe";
            entity.LastName = "Smith";
            entity.UserId = 1;
            entity.Address = "456 River Lane";
            entity.City = "Milwaukee";
            entity.State = "WI";
            entity.ZIP = "53219";
            entity.Phone = "414-456-7890";
            entity.Id = -99;

            //Add the entity to the database
            dc.tblCustomers.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblCustomer entity = dc.tblCustomers.FirstOrDefault();

            //Change property values
            entity.FirstName = "Joe";
            entity.LastName = "Smith";
            entity.UserId = 1;
            entity.Address = "456 River Lane";
            entity.City = "Milwaukee";
            entity.State = "WI";
            entity.ZIP = "53219";
            entity.Phone = "414-456-7890";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {

            tblCustomer entity = dc.tblCustomers.Where(c => c.Id == 2).FirstOrDefault();

            dc.tblCustomers.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

        [TestMethod]
        public void LoadIdTest()
        {
            tblCustomer entity = dc.tblCustomers.Where(entity => entity.Id == 2).FirstOrDefault();
            Assert.AreEqual(entity.Id, 2);
        }
    }
}
