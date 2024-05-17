using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL
{
    public static class ShoppingCartManager
    {
        public static void Add(ShoppingCart cart, Movie movie)
        {
            if (cart != null) { cart.Items.Add(movie); }
        }

        public static void Remove(ShoppingCart cart, Movie movie)
        {
            if (cart != null) { cart.Items.Remove(movie); }
        }

        public static void Checkout(ShoppingCart cart)
        {
            // Make a new order
            Order order = new Order
            {
                CustomerId = 1,
                UserId = 1,
                OrderDate = DateTime.Now,
                ShipDate = DateTime.Now.AddDays(3),
                OrderItems = new List<OrderItem>()
            };

            foreach (Movie item in cart.Items)
            {
                // Make a new orderItem
                OrderItem orderItem = new OrderItem
                {
                    // Set the OrderItem fields for the item
                    MovieId = item.Id,
                    Quantity = 1,
                    Cost = item.Cost
                };

                // Add the orderItem to the order's OrderItems collection
                order.OrderItems.Add(orderItem);

                // Decrement the tblMovie.InStkQty appropriately
                if (item.InStkQty > 0)
                {
                    item.InStkQty--;
                    MovieManager.Update(item);
                }
            }

            // Insert the order into the database
            int result = OrderManager.Insert(order, false);

            if (result > 0)
            {
                // Ensure the OrderId is set on the order and order items
                int orderId = order.Id;

                // Clear out the Shopping Cart object
                cart.Items.Clear();
            }
            else
            {
                // Handle the case where the order insertion failed
                throw new Exception("Failed to insert the order into the database.");
            }
        }

    }
}