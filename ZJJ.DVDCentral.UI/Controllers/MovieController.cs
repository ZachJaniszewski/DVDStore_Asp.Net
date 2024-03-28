using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL;

namespace ZJJ.DVDCentral.UI.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            return View(MovieManager.Load());
        }


        public IActionResult Browse(int? id) 
        {
            var movies = MovieManager.Load(id); 
            return View("Index", movies); 
        }
    }
}
