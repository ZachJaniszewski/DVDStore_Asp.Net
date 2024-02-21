using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utGenre
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, GenreManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = GenreManager.Insert("Drama", ref id, true);
            Assert.AreEqual(4, id);
            Assert.AreEqual(0, results);
        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Genre genre = new Genre
            {
                Description = "Comedy",

            };

            int results = GenreManager.Insert(genre, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Genre genre = GenreManager.LoadById(3);
            genre.Description = "Test";
            int results = GenreManager.Update(genre, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = GenreManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }
    }
}