using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utOrderItem
    {
        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, OrderItemManager.Load().Count);
        }

        [TestMethod]
        public void LoadByOrderIdTest()
        {
            int orderId = OrderItemManager.Load().FirstOrDefault().OrderId;
            Assert.IsTrue(OrderItemManager.LoadByOrderId(orderId).Count > 0);
        }


        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = OrderItemManager.Insert(1, 10, 3, 10, ref id, true);
            Assert.AreEqual(0, results);

        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            OrderItem orderitem = new OrderItem
            {
                OrderId = 1,
                Quantity = 10,
                MovieId = 3,
                Cost = 10

            };

            int results = OrderItemManager.Insert(orderitem, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            OrderItem orderitem = OrderItemManager.LoadById(3);
            orderitem.OrderId = 1;
            int results = OrderItemManager.Update(orderitem, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = OrderItemManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }

    }
}
