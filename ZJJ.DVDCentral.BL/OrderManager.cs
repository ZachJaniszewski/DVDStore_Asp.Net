using Microsoft.EntityFrameworkCore;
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
                         DateTime orderDate,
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

                int orderResults = Insert(order, rollback);
                int totalResults = orderResults;

                id = order.Id;

                return totalResults;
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
                    using (IDbContextTransaction transaction = rollback ? dc.Database.BeginTransaction() : null)
                    {
                        try
                        {
                            // Get the current maximum OrderId and increment it by 1
                            int newOrderId = dc.tblOrders.Any() ? dc.tblOrders.Max(o => o.Id) + 1 : 1;

                            tblOrder orderEntity = new tblOrder
                            {
                                Id = newOrderId, // Manually set the new OrderId
                                CustomerId = order.CustomerId,
                                OrderDate = order.OrderDate,
                                ShipDate = order.ShipDate,
                                UserId = order.UserId
                            };

                            dc.tblOrders.Add(orderEntity);
                            results += dc.SaveChanges();

                            // Retrieve the generated OrderId
                            order.Id = orderEntity.Id;

                            foreach (var item in order.OrderItems)
                            {
                                // Get the current maximum OrderItemId and increment it by 1
                                int newOrderItemId = dc.tblOrderItems.Any() ? dc.tblOrderItems.Max(oi => oi.Id) + 1 : 1;

                                tblOrderItem orderItemEntity = new tblOrderItem
                                {
                                    Id = newOrderItemId, // Manually set the new OrderItemId
                                    OrderId = order.Id, // Set the OrderId
                                    MovieId = item.MovieId,
                                    Quantity = item.Quantity,
                                    Cost = item.Cost
                                };

                                dc.tblOrderItems.Add(orderItemEntity);
                            }

                            results += dc.SaveChanges();

                            if (rollback)
                            {
                                transaction?.Rollback();
                            }
                            else
                            {
                                transaction?.Commit();
                            }

                            // IMPORTANT - BACKFILL THE ORDER ID
                            order.Id = orderEntity.Id;
                        }
                        catch (Exception ex)
                        {
                            // Log the error (assuming you have a logging mechanism)
                            Console.WriteLine("An error occurred while inserting the order: " + ex.Message);

                            if (rollback)
                            {
                                transaction?.Rollback();
                            }
                            throw; // Rethrow the exception after rolling back
                        }
                    }
                }
                return results;
            }
            catch (Exception ex)
            {
                // Log the outer error (if any)
                Console.WriteLine("An error occurred in the OrderManager.Insert method: " + ex.Message);
                throw; // Re-throw the exception to ensure it's not swallowed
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

                    tblOrder entity = dc.tblOrders.FirstOrDefault(o => o.Id == order.Id);

                    if (entity != null)
                    {
                        entity.CustomerId = order.CustomerId;
                        entity.OrderDate = order.OrderDate;
                        entity.ShipDate = order.ShipDate;
                        entity.UserId = order.UserId;

                        results = dc.SaveChanges();

                        // Update the order items
                        foreach (var item in order.OrderItems)
                        {
                            var orderItemEntity = dc.tblOrderItems.FirstOrDefault(oi => oi.Id == item.Id);
                            if (orderItemEntity != null)
                            {
                                orderItemEntity.OrderId = item.OrderId;
                                orderItemEntity.Quantity = item.Quantity;
                                orderItemEntity.MovieId = item.MovieId;
                                orderItemEntity.Cost = item.Cost;
                            }
                        }

                        results += dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Order does not exist");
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
                    var orderDetails = (from o in dc.tblOrders
                                        where o.Id == id
                                        select new
                                        {
                                            o.Id,
                                            o.CustomerId,
                                            o.OrderDate,
                                            o.ShipDate,
                                            o.UserId,
                                            OrderItems = (from oi in dc.tblOrderItems
                                                          join m in dc.tblMovies on oi.MovieId equals m.Id
                                                          where oi.OrderId == o.Id
                                                          select new OrderItem
                                                          {
                                                              Id = oi.Id,
                                                              MovieId = oi.MovieId,
                                                              Quantity = oi.Quantity,
                                                              Cost = (float)oi.Cost,
                                                              OrderId = oi.OrderId,
                                                              MovieTitle = m.Title,
                                                              MovieImagePath = m.ImagePath
                                                          }).ToList()
                                        }).FirstOrDefault();

                    if (orderDetails != null)
                    {
                        Order order = new Order
                        {
                            Id = orderDetails.Id,
                            CustomerId = orderDetails.CustomerId,
                            OrderDate = orderDetails.OrderDate,
                            ShipDate = orderDetails.ShipDate,
                            UserId = orderDetails.UserId,
                            OrderItems = orderDetails.OrderItems
                        };

                        return order;
                    }
                    else
                    {
                        throw new Exception("Order not found.");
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
                     join c in dc.tblCustomers on o.CustomerId equals c.Id
                     join u in dc.tblUsers on o.UserId equals u.Id
                     where o.CustomerId == customerId || customerId == null
                     select new
                     {
                         o.Id,
                         o.CustomerId,
                         o.OrderDate,
                         o.ShipDate,
                         o.UserId,
                         CustomerName = c.FirstName + " " + c.LastName,
                        

                     })
                     .ToList()
                     .ForEach(order => list.Add(new Order
                     {
                         Id = order.Id,
                         CustomerId = order.CustomerId,
                         OrderDate = order.OrderDate,
                         ShipDate = order.ShipDate,
                         UserId = order.UserId,
                         CustomerName = order.CustomerName,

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
