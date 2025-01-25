using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utMovie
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

            Assert.AreEqual(3, dc.tblMovies.Count());
        }

        [TestMethod]

        public void InsertTest()
        {



            //Make an entity
            tblMovie  entity = new tblMovie ();
            entity.Title = "Star Wars: A New Hope";
            entity.Description = "Space based actionm movie";
            entity.FormatId = 3;
            entity.DirectorId = 3;
            entity.RatingId = 3;
            entity.Cost = 10;
            entity.InStkQty = 15;
            entity.ImagePath = "Image goes here";
            entity.Id = -99;

            //Add the entity to the database
            dc.tblMovies.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {

            tblMovie  entity = dc.tblMovies.FirstOrDefault();

            //Change property values
            entity.Title = "Star Wars: A New Hope";
            entity.Description = "Space based actionm movie";
            entity.FormatId = 3;
            entity.DirectorId = 3;
            entity.RatingId = 3;
            entity.Cost = 10;
            entity.InStkQty = 15;
            entity.ImagePath = "Image goes here";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {

            tblMovie  entity = dc.tblMovies.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblMovies.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

        [TestMethod]
        public void LoadIdTest()
        {
            tblMovie  entity = dc.tblMovies.Where(entity => entity.Id == 2).FirstOrDefault();
            Assert.AreEqual(entity.Id, 2);
        }

    }

}
