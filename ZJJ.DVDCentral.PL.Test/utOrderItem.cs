using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utOrderItem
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

            Assert.AreEqual(3, dc.tblOrderItems.Count());
        }

        [TestMethod]

        public void InsertTest()
        {



            //Make an entity
            tblOrderItem entity = new tblOrderItem();
            entity.OrderId = 2;
            entity.Quantity = 10;
            entity.MovieId = 3;
            entity.Cost = 10;
            entity.Id = -99;

            //Add the entity to the database
            dc.tblOrderItems.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblOrderItem entity = dc.tblOrderItems.FirstOrDefault();

            //Change property values
            entity.OrderId = 2;
            entity.Quantity = 10;
            entity.MovieId = 3;
            entity.Cost = 10;

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {

            tblOrderItem entity = dc.tblOrderItems.Where(oi => oi.Id == 2).FirstOrDefault();

            dc.tblOrderItems.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

       
    }
}

    

