using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utOrder
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, OrderManager.Load().Count);
        }

        [TestMethod]
        public void LoadByIdTest()
        {
                
                int id = OrderManager.Load().LastOrDefault().Id;
                Order order = OrderManager.LoadById(id);
                Assert.AreEqual(id, order.Id);
                order.OrderItems = OrderItemManager.LoadByOrderId(id);
                Assert.IsNotNull(order.OrderItems);
                Assert.IsTrue(order.OrderItems.Count > 0);
            
        }


        [TestMethod]
        public void LoadByOrderIdTest()
        {
            int customerid = OrderManager.Load().FirstOrDefault().CustomerId;

            Assert.AreEqual(OrderManager.LoadById(customerid).CustomerId, customerid);
        }



        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = OrderManager.Insert(1, DateTime.Now, DateTime.Now, 2, ref id, true);
            Assert.AreEqual(1, results);

        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Order order = new Order
            {
                CustomerId = 1,
                OrderDate = DateTime.Now,
                ShipDate = DateTime.Now,
                UserId = 2
                
            };

            int results = OrderManager.Insert(order, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void LoadByCustomerIdTest()
        {
            int customerId = OrderManager.Load().FirstOrDefault().CustomerId;
            Assert.AreEqual(OrderManager.LoadById(customerId).CustomerId, customerId);
        }



        [TestMethod]
        public void InsertOrderItemsTest()
        {
            int id = 0; // Initialize id variable
            Order order = new Order
            {
                CustomerId = 99,
                OrderDate = DateTime.Now,
                ShipDate = DateTime.Now,
                UserId = 99,
                OrderItems = new List<OrderItem>()
        {
            new OrderItem
            {
                MovieId = 1,
                Cost = 9,
                Quantity = 8
            },
            new OrderItem
            {
                MovieId = 2,
                Cost = 8,
                Quantity = 2
            }
        }
            };

            int result = OrderManager.Insert(order.CustomerId, order.OrderDate, order.ShipDate, order.UserId, ref id, true);

            Assert.AreEqual(1, result);

           
            order.Id = id;

            foreach (var item in order.OrderItems)
            {
                Assert.AreEqual(order.Id, item.OrderId, "OrderItem's OrderId should match the Order's Id");
            }
        }
        [TestMethod]
        public void UpdateTest()
        {
            Order order = OrderManager.LoadById(3);
            order.CustomerId = 1;
            int results = OrderManager.Update(order, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = OrderManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

    }
}
