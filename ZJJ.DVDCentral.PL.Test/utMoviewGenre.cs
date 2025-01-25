using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test
{
    [TestClass]
    public class utMoviewGenre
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
            tblMovieGenre entity = new tblMovieGenre();
            entity.MovieId = 1;
            entity.GenreId = 2;
            entity.Id = -99;

            //Add the entity to the database
            dc.tblMovieGenres.Add(entity);

            //Commit the changes
            int result = dc.SaveChanges();
            Assert.AreEqual(1, result);

        }

        [TestMethod]

        public void UpdateTest()
        {
            
            var entity = dc.tblMovieGenres.FirstOrDefault();
            if (entity == null)
            {
                Assert.Fail();
                return;
            }

            entity.MovieId += 1; 
            entity.GenreId += 1;

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }


        [TestMethod]
        public void DeleteTest()
        {

            tblMovieGenre entity = dc.tblMovieGenres.Where(mg => mg.Id == 2).FirstOrDefault();

            dc.tblMovieGenres.Remove(entity);
            int result = dc.SaveChanges();

            Assert.AreNotEqual(result, 0);


        }
    }
}
