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
    public static class OrderManager
    {
        public static int Insert(int customerId,
                               DateTime orderDate ,
                               DateTime shipDate,
                               int userId,
                               ref int id,
                               bool rollback = false)
        {
            try
            {
                Order order = new Order
                {
                    CustomerId = customerId,
                    OrderDate = orderDate,
                    ShipDate = shipDate,
                    UserId = userId



                };
                int results = Insert(order, rollback);

                //IMPORTNAT = BACKFILL THE REFERENCE ID
                id = order.Id;


                return 0;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public static int Insert(Order order, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    using (var transaction = dc.Database.BeginTransaction())
                    {
                        try
                        {
                            tblOrder entity = new tblOrder
                            {
                            
                                CustomerId = order.CustomerId,
                                OrderDate = order.OrderDate,
                                ShipDate = order.ShipDate,
                                UserId = order.UserId
                            };

                            dc.tblOrders.Add(entity);
                            dc.SaveChanges();

                          
                            order.Id = entity.Id;

                         
                            foreach (var item in order.OrderItems)
                            {
                                tblOrderItem orderItemEntity = new tblOrderItem
                                {
                                    OrderId = entity.Id, 
                                    MovieId = item.MovieId,
                                    Quantity = item.Quantity,
                                    Cost = item.Cost 
                                };

                                dc.tblOrderItems.Add(orderItemEntity);
                            }

 
                            results += dc.SaveChanges();

                            
                            if (!rollback)
                            {
                                transaction.Commit();
                            }
                            else
                            {
                                transaction.Rollback();
                            }
                        }
                        catch (Exception)
                        {
                            
                            transaction.Rollback();
                            throw; 
                        }
                    }
                }

                return results; 
            }
            catch (Exception)
            {

                throw;
            }

        }


        public static int Update(Order order, bool rollback = false)
        {
            try
            {
                int results = 0;
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Get the row that we are trying to update
                    tblOrder entity = dc.tblOrders.FirstOrDefault(o => o.Id == order.Id);

                    if (entity != null)
                    {
                        entity.CustomerId = order.CustomerId;
                        entity.OrderDate = order.OrderDate;
                        entity.ShipDate = order.ShipDate;
                        entity.UserId = order.UserId;
                   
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
                    tblOrder entity = dc.tblOrders.FirstOrDefault(o => o.Id == id);

                    if (entity != null)
                    {
                        dc.tblOrders.Remove(entity);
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

        public static Order LoadById(int id)
        {

            try
            {
                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                   var entity = dc.tblOrders.FirstOrDefault(o => o.Id == id);

                    if (entity != null)
                    {
                        Order order = new Order
                        {
                            Id = entity.Id,
                            CustomerId = entity.CustomerId,
                            OrderDate = entity.OrderDate,
                            ShipDate = entity.ShipDate,
                            UserId = entity.UserId,
                            OrderItems = new List<OrderItem>()
                         
                        };

                        order.OrderItems = OrderItemManager.LoadByOrderId(order.Id);

                        return order;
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

        public static List<Order> Load(int? customerId = null)
        {
            try
            {
                List<Order> list = new List<Order>();

                using (DVDCentralEntities dc = new DVDCentralEntities())
                {
                    (from o in dc.tblOrders
                     where o.CustomerId == customerId || customerId == null
                     select new
                     {
                         o.Id,
                         o.CustomerId,
                         o.OrderDate,
                         o.ShipDate,
                         o.UserId
                       
                     })
                     .ToList()
                     .ForEach(order => list.Add(new Order
                     {
                         Id = order.Id,
                         CustomerId = order.CustomerId,
                         OrderDate = order.OrderDate,
                         ShipDate = order.ShipDate,
                         UserId = order.UserId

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
