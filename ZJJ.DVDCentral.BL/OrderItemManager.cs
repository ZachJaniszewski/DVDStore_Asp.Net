using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.PL;

namespace ZJJ.DVDCentral.BL
{
    public static class OrderItemManager
    {
        public static int Insert(int orderId,
                               int quantity,
                               int movieId,
                               float cost,
                               ref int id,
                               bool rollback = false)
        {
            try
            {
                OrderItem orderitem = new OrderItem
                {
                    OrderId = orderId,
                    Quantity = quantity,
                    MovieId = movieId,
                    Cost = cost



                };
                int results = Insert(orderitem, rollback);

                //IMPORTNAT = BACKFILL THE REFERENCE ID
                id = orderitem.Id;


                return 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(OrderItem orderitem, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    tblOrderItem entity = new tblOrderItem();

                    if (dc.tblOrderItems.Any())
                    {
                        entity.Id = dc.tblOrderItems.Max(oi => oi.Id) + 1;
                    }
                    else
                    {
                        entity.Id = 1;
                    }


                    entity.Id = dc.tblOrderItems.Any() ? dc.tblOrderItems.Max(oi => oi.Id) + 1 : 1;
                    entity.OrderId = orderitem.OrderId;
                    entity.Quantity = orderitem.Quantity;
                    entity.MovieId = orderitem.MovieId;
                    entity.Cost = orderitem.Cost;


                    //IMPORTANT = BACK FILL THE ID
                    orderitem.Id = entity.Id;

                    dc.tblOrderItems.Add(entity);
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


        public static int Update(OrderItem orderitem, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblOrderItem entity = dc.tblOrderItems.FirstOrDefault(oi => oi.Id == orderitem.Id);

                    if (entity != null)
                    {
                        entity.OrderId = orderitem.OrderId;
                        entity.Quantity = orderitem.Quantity;
                        entity.MovieId = orderitem.MovieId;
                        entity.Cost = orderitem.Cost;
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
                    tblOrderItem entity = dc.tblOrderItems.FirstOrDefault(oi => oi.Id == id);

                    if (entity != null)
                    {
                        dc.tblOrderItems.Remove(entity);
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

        public static OrderItem LoadById(int id)
        {

            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    tblOrderItem entity = dc.tblOrderItems.FirstOrDefault(oi => oi.Id == id);

                    if (entity != null)
                    {
                        return new OrderItem
                        {
                            Id = entity.Id,
                            OrderId = entity.OrderId,
                            Quantity = entity.Quantity,
                            MovieId = entity.MovieId,
                            Cost = (float)Math.Round(entity.Cost, 2)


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

        public static List<OrderItem> LoadByOrderId(int orderId)
        {
            try
            {
                List<OrderItem> orderItems = new List<OrderItem>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    var entities = dc.tblOrderItems.Where(oi => oi.OrderId == orderId).ToList();

                    foreach (var entity in entities)
                    {
                        orderItems.Add(new OrderItem
                        {
                            Id = entity.Id,
                            OrderId = entity.OrderId,
                            Quantity = entity.Quantity,
                            MovieId = entity.MovieId,
                            Cost = (float)Math.Round(entity.Cost, 2)
                      
                        });
                    }

                    return orderItems;
                }
            }
            catch (Exception)
            {
                throw; 
            }
        }
    

    public static List<OrderItem> Load()
        {
            try
            {
                List<OrderItem> list = new List<OrderItem>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from oi in dc.tblOrderItems
                     select new
                     {
                         oi.Id,
                         oi.OrderId,
                         oi.Quantity,
                         oi.MovieId,
                         oi.Cost


                     })
                     .ToList()
                     .ForEach(orderitem=> list.Add(new OrderItem
                     {
                         Id = orderitem.Id,
                         OrderId = orderitem.OrderId,
                         Quantity= orderitem.Quantity,
                         MovieId = orderitem.MovieId,
                         Cost = (float)Math.Round(orderitem.Cost, 2)
                        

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
