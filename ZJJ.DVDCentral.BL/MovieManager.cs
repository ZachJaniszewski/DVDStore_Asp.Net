using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.PL;
using ZJJ.DVDCentral.PL.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;



namespace ZJJ.DVDCentral.BL
{
    public static class MovieManager
    {

        public static int Insert(string title,
                                string description,
                                int formatId,
                                int directorId,
                                int ratingId,
                                float cost,
                                int instkqty,
                                string imagepath,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Movie movie  = new Movie 
                {
                   Title = title,
                   Description = description,
                   FormatId = formatId,
                   DirectorId = directorId,
                   RatingId = ratingId,
                   Cost = cost,
                   InStkQty = instkqty,
                   ImagePath = imagepath


                };
                int results = Insert(movie , rollback);

                //IMPORTNAT = BACKFILL THE REFERENCE ID
                id = movie .Id;


                return 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(Movie  movie , bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblMovie  entity = new tblMovie ();

                    if (dc.tblMovies.Any())
                    {
                        entity.Id = dc.tblMovies.Max(m => m.Id) + 1;
                    }
                    else
                    {
                        entity.Id = 1;
                    }


                    entity.Id = dc.tblMovies.Any() ? dc.tblMovies.Max(m => m.Id) + 1 : 1;
                    entity.Title = movie.Title;
                    entity.Description = movie.Description;
                    entity.FormatId = movie .FormatId;
                    entity.DirectorId = movie .DirectorId;
                    entity.RatingId = movie .RatingId;
                    entity.Cost = movie .Cost;
                    entity.InStkQty = movie .InStkQty;
                    entity.ImagePath = movie.ImagePath;



                    //IMPORTANT = BACK FILL THE ID
                    movie .Id = entity.Id;

                    dc.tblMovies.Add(entity);
                    results = dc.SaveChanges();

                    if (rollback) transaction.Rollback();


                }

                return results;
            }
            catch (Exception)
            {

                throw;
            }

        }


        public static int Update(Movie movie, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblMovie entity = dc.tblMovies.FirstOrDefault(m => m.Id == movie.Id);

                    if (entity != null)
                    {
                        entity.Title = movie.Title;
                        entity.Description = movie.Description;
                        entity.FormatId = movie.FormatId;
                        entity.DirectorId = movie.DirectorId;
                        entity.RatingId = movie.RatingId;
                        entity.Cost = movie.Cost;
                        entity.InStkQty = movie.InStkQty;
                        entity.ImagePath = movie.ImagePath;

                        results = dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist");
                    }

                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static int Delete(int id, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblMovie entity = dc.tblMovies.FirstOrDefault(m => m.Id == id);

                    if (entity != null)
                    {
                        dc.tblMovies.Remove(entity);
                        results = dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist");
                    }

                    if (rollback) transaction.Rollback();
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static Movie LoadById(int id)
        {

            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    tblMovie entity = dc.tblMovies.FirstOrDefault(m => m.Id == id);

                    if (entity != null)
                    {
                        return new Movie
                        {
                            Id = entity.Id,
                            Title = entity.Title,
                            Description = entity.Description,
                            FormatId = entity.FormatId,
                            DirectorId = entity.DirectorId,
                            RatingId = entity.RatingId,
                            Cost = Convert.ToSingle(entity.Cost),
                            InStkQty = entity.InStkQty,
                            ImagePath = entity.ImagePath

                        };
                    }
                    else
                    {
                        return null;
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Movie> Load(int? genreId = null)
        {
            try
            {
                List<Movie> list = new List<Movie>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    var movies = (from m in dc.tblMovies
                                  join d in dc.tblDirectors on m.DirectorId equals d.Id
                                  join f in dc.tblFormats on m.FormatId equals f.Id
                                  join r in dc.tblRatings on m.RatingId equals r.Id
                                  join mg in dc.tblMovieGenres on m.Id equals mg.MovieId into movieGenres
                                  from mg in movieGenres.DefaultIfEmpty()
                                  join g in dc.tblGenres on mg.GenreId equals g.Id into genres
                                  where mg.GenreId == genreId || genreId == null
                                  select new
                                  {
                                      m.Id,
                                      m.Title,
                                      m.Description,
                                      m.FormatId,
                                      m.DirectorId,
                                      m.RatingId,
                                      m.Cost,
                                      m.InStkQty,
                                      m.ImagePath,
                                      DirectorName = d.FirstName + " " + d.LastName,
                                      FormatDescription = f.Description,
                                      RatingDescription = r.Description,
                                      GenreNames = string.Join(", ", genres.Select(x => x.Description))
                                  }).ToList();

                    movies.ForEach(movie => list.Add(new Movie
                    {
                        Id = movie.Id,
                        Title = movie.Title,
                        Description = movie.Description,
                        FormatId = movie.FormatId,
                        DirectorId = movie.DirectorId,
                        RatingId = movie.RatingId,
                        Cost = Convert.ToSingle(movie.Cost),
                        InStkQty = movie.InStkQty,
                        ImagePath = movie.ImagePath,
                        DirectorName = movie.DirectorName,
                        FormatDescription = movie.FormatDescription,
                        RatingDescription = movie.RatingDescription,
                        GenreNames = movie.GenreNames
                    }));

                }

                return list;
            }
            catch (Exception)
            {

                throw;
            }


        }
    }
}
