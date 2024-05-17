using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZJJ.DVDCentral.BL.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [DisplayName("Order Id")]
        public int OrderId { get; set; }

        public int Quantity { get; set; }

        [DisplayName("Movie Id")]
        public int MovieId { get; set; }

        public float Cost { get; set; }

        public string MovieTitle { get; set; }
        public string MovieImagePath { get; set; }


    }
}
