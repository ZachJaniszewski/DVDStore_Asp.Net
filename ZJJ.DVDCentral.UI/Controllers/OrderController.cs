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
                            .Join(context.tblMovies, oi => oi.MovieId, m => m.Id, (oi, m) => new { OrderItem = oi, Movie = m })
                            .Select(oim => new OrderItem
                            {
                                Id = oim.OrderItem.Id,
                                OrderId = oim.OrderItem.OrderId,
                                Quantity = oim.OrderItem.Quantity,
                                MovieId = oim.OrderItem.MovieId,
                                Cost = (float)oim.OrderItem.Cost,
                                MovieTitle = oim.Movie.Title,
                                MovieImagePath = oim.Movie.ImagePath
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
                var order = OrderManager.LoadById(orderId);

                if (order == null)
                {
                    return NotFound();
                }

                var customer = CustomerManager.LoadById(order.CustomerId);

                var viewModel = new CustomerOrdersVM
                {
                    OrderId = order.Id,
                    CustomerName = customer.FirstName + " " + customer.LastName,
                    OrderDate = order.OrderDate,
                    ShipDate = order.ShipDate,
                    OrderItems = order.OrderItems.Select(item => new OrderItemDetail
                    {
                        Id = item.Id,
                        MovieId = item.MovieId,
                        Quantity = item.Quantity,
                        Cost = item.Cost,
                        MovieTitle = item.MovieTitle,
                        MovieImagePath = item.MovieImagePath

                    }).ToList(),
                    SubTotal = order.OrderItems.Sum(item => item.Cost * item.Quantity),
                    Tax = order.OrderItems.Sum(item => item.Cost * item.Quantity) * 0.055,
                    Total = order.OrderItems.Sum(item => item.Cost * item.Quantity) * 1.055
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
        [HttpPost]
        public IActionResult Create(Order order)
        {
            try
            {
                int result = OrderManager.Insert(order);
                if (result > 0)
                {
                    foreach (var item in order.OrderItems)
                    {
                        item.OrderId = order.Id; 
                        OrderItemManager.Insert(item);
                    }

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

            var viewModel = new CustomerOrdersVM
            {
                OrderId = order.Id,
                CustomerName = customer.FirstName + " " + customer.LastName,
                OrderDate = order.OrderDate,
                ShipDate = order.ShipDate,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDetail
                {
                    MovieId = oi.MovieId,
                    MovieTitle = oi.MovieTitle,
                    MovieImagePath = oi.MovieImagePath,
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
                    OrderItems = viewModel.OrderItems.Select(oi => new OrderItem
                    {
                        Id = oi.Id,
                        OrderId = viewModel.OrderId, 
                        MovieId = oi.MovieId,
                        Quantity = oi.Quantity,
                        Cost = oi.Cost
                    }).ToList()
                };

           
                var existingOrderItems = OrderItemManager.LoadByOrderId(order.Id);

             
                foreach (var existingItem in existingOrderItems)
                {
                    var updatedItem = order.OrderItems.FirstOrDefault(oi => oi.Id == existingItem.Id);
                    if (updatedItem != null)
                    {
                        existingItem.Quantity = updatedItem.Quantity;
                        existingItem.MovieId = updatedItem.MovieId;
                        existingItem.Cost = updatedItem.Cost;
                        OrderItemManager.Update(existingItem, rollback);
                    }
                }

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
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.OrderItems = order.OrderItems;
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                int result = OrderManager.Delete(id);
                if (result > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "Failed to delete the order.");
                    var order = OrderManager.LoadById(id);
                    ViewBag.OrderItems = order.OrderItems;
                    return View(order);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while deleting the order.");
                var order = OrderManager.LoadById(id);
                ViewBag.OrderItems = order.OrderItems;
                return View(order);
            }
        }




    }
}