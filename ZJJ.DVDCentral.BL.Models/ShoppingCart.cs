using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ZJJ.DVDCentral.BL.Models
{
    public class ShoppingCart
    {
        //const double ITEM_COST = 10;
        public List<Movie> Items { get; set; } = new List<Movie>();

        public int NumberOfItems { get { return Items.Count; } }

        [DisplayFormat(DataFormatString = "{0:C}")]

        public double SubTotal
        {
            get
            {
                double Total_Cost = 0.00;
                foreach (Movie item in Items)
                {
                    Total_Cost += item.Cost;
                }
                return Total_Cost;
            }

        }
        [DisplayFormat(DataFormatString = "{0:C}")]

        public double Tax { get { return SubTotal * .055; } }

        [DisplayFormat(DataFormatString = "{0:C}")]

        public double Total { get { return SubTotal + Tax; } }

    }
}
