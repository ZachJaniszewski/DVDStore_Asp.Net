using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL;

namespace ZJJ.DVDCentral.UI.Controllers
{
    public class OrderItemController : Controller
    {
        public IActionResult Index()
        {
            return View(OrderItemManager.Load());
        }
    }
}
