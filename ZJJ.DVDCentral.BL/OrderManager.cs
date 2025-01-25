using Microsoft.EntityFrameworkCore;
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
                    IDbContextTransaction transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    // Generate a new order ID
                    int newOrderId = dc.tblOrders.Any() ? dc.tblOrders.Max(o => o.Id) + 1 : 1;

                    tblOrder orderEntity = new tblOrder
                    {
                        Id = newOrderId, // Assign the new order ID
                        CustomerId = order.CustomerId,
                        OrderDate = order.OrderDate,
                        ShipDate = order.ShipDate,
                        UserId = order.UserId
                    };

                    
                    dc.tblOrders.Add(orderEntity);
                    results += dc.SaveChanges();

                   
                    order.Id = orderEntity.Id;

             
                    int lastOrderItemId = dc.tblOrderItems.Any() ? dc.tblOrderItems.Max(oi => oi.Id) : 0;

                   
                    foreach (var item in order.OrderItems)
                    {
                        lastOrderItemId++;
                        tblOrderItem orderItemEntity = new tblOrderItem
                        {
                            Id = lastOrderItemId,
                            OrderId = order.Id,
                            MovieId = item.MovieId,
                            Quantity = item.Quantity,
                            Cost = item.Cost
                        };

                        dc.tblOrderItems.Add(orderItemEntity);
                    }

                    results += dc.SaveChanges();

                    if (rollback)
                    {
                        transaction.Rollback();
                    }
                    else
                    {
                        transaction?.Commit();
                    }
                }
                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred in the OrderManager.Insert method: " + ex.Message);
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
            using (var context = new DVDCentralEntities())
            {
                var order = context.tblOrders
                    .Where(o => o.Id == id)
                    .Join(context.tblCustomers, o => o.CustomerId, c => c.Id, (o, c) => new { Order = o, Customer = c })
                    .Select(oc => new Order
                    {
                        Id = oc.Order.Id,
                        CustomerId = oc.Order.CustomerId,
                        CustomerName = oc.Customer.FirstName + " " + oc.Customer.LastName,
                        OrderDate = oc.Order.OrderDate,
                        ShipDate = oc.Order.ShipDate,
                        UserId = oc.Order.UserId,
                        OrderItems = context.tblOrderItems
                            .Where(oi => oi.OrderId == oc.Order.Id)
                            .Join(context.tblMovies, oi => oi.MovieId, m => m.Id, (oi, m) => new OrderItem
                            {
                                Id = oi.Id,
                                OrderId = oi.OrderId,
                                Quantity = oi.Quantity,
                                MovieId = oi.MovieId,
                                Cost = (float)oi.Cost,
                                MovieTitle = m.Title,
                                MovieImagePath = m.ImagePath
                            })
                            .ToList()
                    })
                    .FirstOrDefault();

                if (order != null)
                {
              
                    order.SubTotal = order.OrderItems.Sum(oi => oi.Cost * oi.Quantity);
                    order.Tax = order.SubTotal * 0.055; 
                    order.Total = order.SubTotal + order.Tax;
                }

                return order;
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
