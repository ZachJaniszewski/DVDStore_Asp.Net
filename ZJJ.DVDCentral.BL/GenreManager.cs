using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.PL;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.BL
{
    public static class GenreManager
    {
        public static int Insert(string description,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Genre genre = new Genre
                {
                    Description = description
                    


                };
                int results = Insert(genre, rollback);

                //IMPORTNAT = BACKFILL THE REFERENCE ID
                id = genre.Id;


                return 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(Genre genre, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblGenre entity = new tblGenre();

                    if (dc.tblGenres.Any())
                    {
                        entity.Id = dc.tblGenres.Max(g => g.Id) + 1;
                    }
                    else
                    {
                        entity.Id = 1;
                    }


                    entity.Id = dc.tblGenres.Any() ? dc.tblGenres.Max(g => g.Id) + 1 : 1;
                    entity.Description = genre.Description;
                    

                    //IMPORTANT = BACK FILL THE ID
                    genre.Id = entity.Id;

                    dc.tblGenres.Add(entity);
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


        public static int Update(Genre genre, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblGenre entity = dc.tblGenres.FirstOrDefault(g => g.Id == genre.Id);

                    if (entity != null)
                    {
                        entity.Description = genre.Description;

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
                    tblGenre entity = dc.tblGenres.FirstOrDefault(g => g.Id == id);

                    if (entity != null)
                    {
                        dc.tblGenres.Remove(entity);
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

        public static Genre LoadById(int id)
        {

            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    tblGenre entity = dc.tblGenres.FirstOrDefault(g => g.Id == id);

                    if (entity != null)
                    {
                        return new Genre
                        {
                            Id = entity.Id,
                            Description = entity.Description,

                        };
                    }
                    else
                    {
                        throw new Exception();
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public static List<Genre> Load()
        {
            try
            {
                List<Genre> list = new List<Genre>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from g in dc.tblGenres
                     select new
                     {
                         g.Id,
                         g.Description,
                        
                     })
                     .ToList()
                     .ForEach(genre=> list.Add(new Genre
                     {
                         Id = genre.Id,
                         Description = genre.Description
                        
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
