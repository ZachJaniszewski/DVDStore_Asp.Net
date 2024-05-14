using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.BL;
using Microsoft.AspNetCore.Http.Extensions;
using ZJJ.DVDCentral.UI.Models;
using Microsoft.EntityFrameworkCore;
using ZJJ.DVDCentral.UI.ViewModels;
using ZJJ.DVDCentral.PL;

namespace ZJJ.DVDCentral.UI.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            using (var context = new DVDCentralEntities())
            {
                var orders = context.tblOrders
                    .Join(context.tblCustomers, o => o.CustomerId, c => c.Id, (o, c) => new { Order = o, Customer = c })
                    .Select(oc => new Order
                    {
                        Id = oc.Order.Id,
                        CustomerId = oc.Order.CustomerId,
                        CustomerName = oc.Customer.FirstName + " " + oc.Customer.LastName,
                        OrderDate = oc.Order.OrderDate,
                        ShipDate = oc.Order.ShipDate,
                        UserId = oc.Customer.UserId,
                        OrderItems = context.tblOrderItems
                            .Where(oi => oi.OrderId == oc.Order.Id)
                            .Select(oi => new OrderItem
                            {
                                Id = oi.Id,
                                OrderId = oi.OrderId,
                                Quantity = oi.Quantity,
                                MovieId = oi.MovieId,
                                Cost = (float)oi.Cost 
                            })
                            .ToList()
                    })
                    .ToList();

                return View(orders);
            }
        }

        public IActionResult Details(int orderId)
        {
            using (var context = new DVDCentralEntities())
            {
                var order = (from o in context.tblOrders
                             join c in context.tblCustomers on o.CustomerId equals c.Id
                             where o.Id == orderId
                             select new
                             {
                                 o.Id,
                                 o.OrderDate,
                                 o.ShipDate,
                                 c.FirstName,
                                 c.LastName,
                                 c.UserId,
                                 OrderItems = (from oi in context.tblOrderItems
                                               join m in context.tblMovies on oi.MovieId equals m.Id
                                               where oi.OrderId == o.Id
                                               select new
                                               {
                                                   oi.MovieId,
                                                   oi.Quantity,
                                                   oi.Cost,
                                                   m.Title,
                                                   m.ImagePath
                                               }).ToList()
                             }).FirstOrDefault();

                if (order == null)
                {
                    return NotFound();
                }

                var viewModel = new CustomerOrdersVM
                {
                    OrderId = order.Id,
                    CustomerName = order.FirstName + " " + order.LastName,
                    OrderDate = order.OrderDate,
                    ShipDate = order.ShipDate,
                    SubTotal = (double)order.OrderItems.Sum(item => item.Cost * item.Quantity),
                    Tax = (double)(order.OrderItems.Sum(item => item.Cost * item.Quantity) * 0.055),
                    Total = (double)(order.OrderItems.Sum(item => item.Cost * item.Quantity) * 1.055),
                    OrderItems = order.OrderItems.Select(item => new OrderItemDetail
                    {
                        MovieId = item.MovieId,
                        Quantity = item.Quantity,
                        Cost = (float)item.Cost,
                        MovieTitle = item.Title,
                        MovieImagePath = item.ImagePath
                    }).ToList()
                };

                return View(viewModel);
            }
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Create an Order";
            if (Authenticate.IsAuthenticated(HttpContext))
                return View();
            else
                return RedirectToAction("Login", "User", new { returnUrl = UriHelper.GetDisplayUrl(HttpContext.Request) });
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            try
            {
                int result = OrderManager.Insert(order);
                if (result > 0)
                {
                    HttpContext.Session.Remove("Cart");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create the order.");
                    return View(order);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while creating the order.");
                return View(order);
            }
        }

        public IActionResult Edit(int id)
        {
            var order = OrderManager.LoadById(id);
            var customer = CustomerManager.LoadById(order.CustomerId);
            var orderItems = OrderItemManager.LoadByOrderId(id);

            var viewModel = new CustomerOrdersVM
            {
                OrderId = order.Id,
                CustomerName = customer.FirstName + " " + customer.LastName,
                OrderDate = order.OrderDate,
                ShipDate = order.ShipDate,
                OrderItems = orderItems.Select(oi => new OrderItemDetail
                {
                    MovieId = oi.MovieId,
                    MovieTitle = MovieManager.LoadById(oi.MovieId).Title,
                    Quantity = oi.Quantity,
                    Cost = oi.Cost
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(int id, CustomerOrdersVM viewModel, bool rollback = false)
        {
            try
            {
                var order = new Order
                {
                    Id = viewModel.OrderId,
                    CustomerId = CustomerManager.LoadById(viewModel.OrderId).Id,
                    OrderDate = viewModel.OrderDate,
                    ShipDate = viewModel.ShipDate,
                  
                };

                int result = OrderManager.Update(order, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(viewModel);
            }
        }

        public IActionResult Delete(int id)
        {
            var order = OrderManager.LoadById(id);
            ViewBag.OrderItems = OrderItemManager.LoadByOrderId(id);
            return View(order);
        }

        [HttpPost]
        public IActionResult Delete(int id, Order order, bool rollback = false)
        {
            try
            {
                int result = OrderManager.Delete(id, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(order);
            }
        }

       


    }
}