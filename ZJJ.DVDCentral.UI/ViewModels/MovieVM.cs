using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;

namespace ZJJ.DVDCentral.UI.ViewModels
{
    public class MovieVM
    {
        public Movie Movie { get; set; } 
        public List<Director> Directors { get; set; }
        public List<Genre> Genres { get; set; }
        public List<Rating> Ratings { get; set; }
        public List<Format> Formats { get; set; }

        [DisplayName("Genres")]
        public List<int> SelectedGenreIds { get; set; }
        public IFormFile File { get; set; }
    }

   
}





