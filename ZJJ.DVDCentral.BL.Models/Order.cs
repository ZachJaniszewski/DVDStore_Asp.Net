using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZJJ.DVDCentral.BL.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        [DisplayName("Order Date")]
        public DateTime OrderDate { get; set; }

        [DisplayName("Ship Date")]
        public DateTime ShipDate { get; set; }

        [DisplayName("User Number")]
        public int UserId { get; set; }

        public List<OrderItem> OrderItems { get; set;} = new List<OrderItem>();


        [DisplayName("Customer Name")]
        public string CustomerName { get; set; }

        [DisplayName("Username")]
        public string Username { get; set; }


        public double SubTotal { get; set; }
        public double Tax { get; set; }
        public double Total { get; set; }
    }
}
