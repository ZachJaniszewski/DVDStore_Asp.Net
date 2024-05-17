namespace ZJJ.DVDCentral.UI.ViewModels
{
    public class CustomerOrdersVM
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string Username { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime ShipDate { get; set; }
        public double SubTotal { get; set; }
        public double Tax { get; set; }
        public double Total { get; set; }
        public List<OrderItemDetail> OrderItems { get; set; }
    }

    public class OrderItemDetail
    {
        public int Id { get; set; }
        public int MovieId { get; set; } 
        public string MovieTitle { get; set; }
        public string MovieImagePath { get; set; }
        public int Quantity { get; set; }
        public float Cost { get; set; }
    }
}


