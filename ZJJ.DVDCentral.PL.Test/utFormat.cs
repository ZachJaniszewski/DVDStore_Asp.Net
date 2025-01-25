using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utFormat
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

            Assert.AreEqual(3, dc.tblFormats.Count());
        }

        [TestMethod]

        public void InsertTest()
        {



            //Make an entity
            tblFormat entity = new tblFormat();
            entity.Description = "VHS";
            entity.Id = -99;

            //Add the entity to the database
            dc.tblFormats.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblFormat entity = dc.tblFormats.FirstOrDefault();

            //Change property values
            entity.Description = "VHS";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {

            tblFormat entity = dc.tblFormats.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblFormats.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

        [TestMethod]
        public void LoadIdTest()
        {
            tblFormat entity = dc.tblFormats.Where(entity => entity.Id == 2).FirstOrDefault();
            Assert.AreEqual(entity.Id, 2);
        }
    }
}
