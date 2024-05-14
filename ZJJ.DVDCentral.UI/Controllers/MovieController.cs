using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL;
using ZJJ.DVDCentral.UI.Models;
using ZJJ.DVDCentral.UI.ViewModels;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZJJ.DVDCentral.PL;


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

        public IActionResult Details(int id)
        {
            return View(MovieManager.LoadById(id));
        }

        public IActionResult Create()
        {
            ViewBag.Title = "Create a Movie";

            MovieVM movieVM = new MovieVM();

            movieVM.Movie = new Movie();
            movieVM.Directors = DirectorManager.Load();
            movieVM.Genres = GenreManager.Load();
            movieVM.Ratings = RatingManager.Load();
            movieVM.Formats = FormatManager.Load();

            if (Authenticate.IsAuthenticated(HttpContext))
                return View(movieVM);
            else
                return RedirectToAction("Login", "User", new { returnUrl = UriHelper.GetDisplayUrl(HttpContext.Request) });
        }

        [HttpPost]
        public IActionResult Create(MovieVM movieVM)
        {
            try
            {
                int result = MovieManager.Insert(movieVM.Movie);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {

                throw;
            }
        }


        public IActionResult Edit(int id)
        {
            if (Authenticate.IsAuthenticated(HttpContext))
            {
                MovieVM movieVM = new MovieVM();
                movieVM.Movie = MovieManager.LoadById(id);

                if (movieVM.Movie == null)
                {
                    
                    return NotFound(); 
                }

                movieVM.Directors = DirectorManager.Load();
                movieVM.Genres = GenreManager.Load();
                movieVM.Ratings = RatingManager.Load();
                movieVM.Formats = FormatManager.Load();

                return View(movieVM);
            }
            else
            {
                return RedirectToAction("Login", "User", new { returnUrl = UriHelper.GetDisplayUrl(HttpContext.Request) });
            }
        }

        [HttpPost]
        public IActionResult Edit(int id, MovieVM movieVM, bool rollback = false)
        {
            try
            {
           
                int result = MovieManager.Update(movieVM.Movie, rollback);
               

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(movieVM);
            }
        }


        public IActionResult Delete(int id)
        {
            return View(MovieManager.LoadById(id));
        }

        [HttpPost]
        public IActionResult Delete(int id, Movie movie, bool rollback = false)
        {
            try
            {
                int result = MovieManager.Delete(id, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(movie);
            }
        }

  
    }
}
