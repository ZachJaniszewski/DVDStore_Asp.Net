using Microsoft.EntityFrameworkCore.Storage;
using NuGet.ContentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.PL;

namespace ZJJ.DVDCentral.BL
{
    public static class MovieGenreManager
    {

        public static int Insert(int movieId, int genreId)
        {
            using (var dc = new DVDCentralEntities())
            {
          
                var nextId = dc.tblMovieGenres.Any() ? dc.tblMovieGenres.Max(mg => mg.Id) + 1 : 1;

                var movieGenre = new tblMovieGenre
                {
                    Id = nextId, 
                    MovieId = movieId,
                    GenreId = genreId,
                };

                dc.tblMovieGenres.Add(movieGenre);
                dc.SaveChanges();
                return movieGenre.Id; 
            }
        }
    


    public static bool Delete(int movieGenreId)
        {
            using (var dc = new DVDCentralEntities())
            {
                var entity = dc.tblMovieGenres.Find(movieGenreId);
                if (entity != null)
                {
                    dc.tblMovieGenres.Remove(entity);
                    dc.SaveChanges();
                    return true; 
                }
                return false; 
            }
        }
    }
}