using Microsoft.AspNetCore.Mvc;
using ZJJ.DVDCentral.BL;

namespace ZJJ.DVDCentral.UI.ViewComponents
{
    public class Sidebar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var genres = GenreManager.Load(); 
            return View(genres); 
        }

    }

}



