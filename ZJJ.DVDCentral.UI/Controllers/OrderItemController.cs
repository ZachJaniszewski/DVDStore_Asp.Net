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
            var order = OrderItemManager.LoadById(id);
            ViewBag.OrderItems = OrderItemManager.LoadByOrderId(id);
            return View(order);
        }

        [HttpPost]
        public IActionResult Remove(int id, Order order, bool rollback = false)
        {
            try
            {
                int result = OrderItemManager.Delete(id, rollback);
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
