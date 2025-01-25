using Microsoft.EntityFrameworkCore.Storage;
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
    public static class RatingManager
    {

        public static int Insert(string description,
                                ref int id,
                                bool rollback = false)
        {
            try
            {
                Rating rating = new Rating
                {
                    Description = description,
                   



                };
                int results = Insert(rating, rollback);

                //IMPORTNAT = BACKFILL THE REFERENCE ID
                id = rating.Id;


                return 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(Rating rating, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblRating entity = new tblRating();

                    if (dc.tblRatings.Any())
                    {
                        entity.Id = dc.tblRatings.Max(r=> r.Id) + 1;
                    }
                    else
                    {
                        entity.Id = 1;
                    }


                    entity.Id = dc.tblRatings.Any() ? dc.tblRatings.Max(r => r.Id) + 1 : 1;
                    entity.Description = rating.Description;
                   


                    //IMPORTANT = BACK FILL THE ID
                    rating.Id = entity.Id;

                    dc.tblRatings.Add(entity);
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


        public static int Update(Rating rating, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblRating entity = dc.tblRatings.FirstOrDefault(r => r.Id == rating.Id);

                    if (entity != null)
                    {
                        entity.Description = rating.Description;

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
                    tblRating entity = dc.tblRatings.FirstOrDefault(r => r.Id == id);

                    if (entity != null)
                    {
                        dc.tblRatings.Remove(entity);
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

        public static Rating LoadById(int id)
        {

            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    tblRating entity = dc.tblRatings.FirstOrDefault(r => r.Id == id);

                    if (entity != null)
                    {
                        return new Rating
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
            

        public static List<Rating> Load()
        {
            try
            {
                List<Rating> list = new List<Rating>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from r in dc.tblRatings
                     select new
                     {
                         r.Id,
                         r.Description
                        

                     })
                     .ToList()
                     .ForEach(rating => list.Add(new Rating
                     {
                         Id = rating.Id,
                         Description = rating.Description
                         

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
