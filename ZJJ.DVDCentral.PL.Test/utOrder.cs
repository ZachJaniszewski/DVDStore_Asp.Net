using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utOrder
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

            Assert.AreEqual(3, dc.tblOrders.Count());
        }

        [TestMethod]

        public void InsertTest()
        {

            //Make an entity
            tblOrder entity = new tblOrder();
            entity.CustomerId = 1;
            entity.OrderDate = DateTime.Now;
            entity.ShipDate = DateTime.Now;
            entity.UserId = 2;
            entity.Id = -99;

            //Add the entity to the database
            dc.tblOrders.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblOrder entity = dc.tblOrders.FirstOrDefault();

            //Change property values
            entity.CustomerId = 1;
            entity.OrderDate = DateTime.Now;
            entity.ShipDate = DateTime.Now;
            entity.UserId = 2;

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {

            tblOrder entity = dc.tblOrders.Where(o => o.Id == 2).FirstOrDefault();

            dc.tblOrders.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

        [TestMethod]
        public void LoadIdTest()
        {
            tblOrder entity = dc.tblOrders.Where(entity => entity.Id == 2).FirstOrDefault();
            Assert.AreEqual(entity.Id, 2);
        }

    }
}

