using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utMovieGenre
    {
      
        [TestMethod]
        public void InsertTest()
        {
            int movieId = 1; 
            int genreId = 2; 

            var newMovieGenreId = MovieGenreManager.Insert(movieId, genreId);

          
            Assert.IsTrue(newMovieGenreId > 0);
       }
    

    [TestMethod]
        public void DeleteTest()
        {
            
            int movieId = 1;
            int genreId = 2;
            var newMovieGenreId = MovieGenreManager.Insert(movieId, genreId);

            var deleted = MovieGenreManager.Delete(newMovieGenreId);

            
            Assert.IsTrue(deleted);  
        }
    }
}
