using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
   public class utMovie
    {

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, MovieManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = MovieManager.Insert("Taxi Driver", "Dark and gritty action film", 1, 1, 1, 10, 15, "image here", ref id, true);
            Assert.AreEqual(4, id);
            Assert.AreEqual(0, results);
        }


        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Movie movie = new Movie
            {
                Title = "Star Wars",
                Description = "Action Movie",
                FormatId = 1, 
                DirectorId = 1,
                RatingId = 1,
                Cost = 10,
                InStkQty = 15,
                ImagePath = "Inset Image"



            };

            int results = MovieManager.Insert(movie, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Movie movie = MovieManager.LoadById(3);
            movie.Title = "Test";
            int results = MovieManager.Update(movie, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = MovieManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }
    }
}
    

