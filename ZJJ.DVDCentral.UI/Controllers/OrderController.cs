using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL.Models;
using ZJJ.DVDCentral.BL;
using Microsoft.AspNetCore.Http.Extensions;
using ZJJ.DVDCentral.UI.Models;

namespace ZJJ.DVDCentral.UI.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View(OrderManager.Load());
        }

        public IActionResult Details(int id)
        {
            var order = OrderManager.LoadById(id);
            ViewBag.OrderItems = OrderItemManager.LoadByOrderId(id); 
            return View(order);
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
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public IActionResult Edit(int id)
        {
            var order = OrderManager.LoadById(id);
            ViewBag.OrderItems = OrderItemManager.LoadByOrderId(id);
            return View(order);
        }

        [HttpPost]
        public IActionResult Edit(int id, Order order, bool rollback = false)
        {
            try
            {
                int result = OrderManager.Update(order, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(order);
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