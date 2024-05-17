using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ZJJ.DVDCentral.BL;
using ZJJ.DVDCentral.UI.Models;

namespace ZJJ.DVDCentral.UI.Controllers
{
    public class OrderItemController : Controller
    {
        public IActionResult Index()
        {
            return View(OrderItemManager.Load());
        }

        public IActionResult Details(int id)
        {
            var orderItem = OrderItemManager.LoadById(id);
            if (orderItem == null)
            {
                return NotFound();
            }
            return View(orderItem);
        }


        public IActionResult Remove(int id)
        {
            var orderItem = OrderItemManager.LoadById(id);
            if (orderItem == null)
            {
                return NotFound();
            }

            var order = OrderManager.LoadById(orderItem.OrderId);
            ViewBag.OrderItems = OrderItemManager.LoadByOrderId(orderItem.OrderId);
            return View(order);
        }

        [HttpPost]
            public IActionResult Remove(int id, int orderId, bool rollback = false)
            {
                try
                {
                    int result = OrderItemManager.Delete(id, rollback);
                    if (result > 0)
                    {
                        
                        return RedirectToAction("Edit", "Order", new { id = orderId });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to remove the order item.");
                        return RedirectToAction("Edit", "Order", new { id = orderId });
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return RedirectToAction("Edit", "Order", new { id = orderId });
                }
            }
        }

    }


