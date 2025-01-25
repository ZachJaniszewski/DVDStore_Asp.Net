
using System.Xml;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utGenre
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

            Assert.AreEqual(3, dc.tblGenres.Count());
        }

        [TestMethod]

        public void InsertTest()
        {



            //Make an entity
            tblGenre entity = new tblGenre();
            entity.Description = "Comedy";
            entity.Id = -99;

            //Add the entity to the database
            dc.tblGenres.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {
            
            tblGenre entity = dc.tblGenres.FirstOrDefault();

            //Change property values
            entity.Description = "Comedy";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);


        }


        [TestMethod]
        public void DeleteTest()
        {
           
            tblGenre entity = dc.tblGenres.Where(e => e.Id == 2).FirstOrDefault();

            dc.tblGenres.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }

        [TestMethod]
        public void LoadIdTest()
        {
            tblGenre entity = dc.tblGenres.Where(entity => entity.Id == 2).FirstOrDefault();
            Assert.AreEqual(entity.Id, 2);
        }

    }

}