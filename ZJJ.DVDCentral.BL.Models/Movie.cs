using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZJJ.DVDCentral.BL.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        [DisplayName("Format")]
        public int FormatId { get; set; }

        [DisplayName("Director")]
        public int DirectorId { get; set; }

        [DisplayName("Rating")]
        public int RatingId { get; set; }

        public float Cost { get; set; }

        [DisplayName("Quantity")]
        public int InStkQty { get; set; }

        [DisplayName("Image")]
        public string? ImagePath { get; set; }

        public string DirectorName { get; set; }
        public string FormatDescription { get; set; }
        public string RatingDescription { get; set; }
        public string GenreNames { get; set; }





    }
}
