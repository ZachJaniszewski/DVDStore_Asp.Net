using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZJJ.DVDCentral.BL.Models;

namespace ZJJ.DVDCentral.BL.Test
{
    [TestClass]
    public class utDirector
    {

        [TestMethod]
        public void LoadTest()
        {
            Assert.AreEqual(3, DirectorManager.Load().Count);
        }

        [TestMethod]
        public void InsertTest()
        {
            int id = 0;
            int results = DirectorManager.Insert("James", "Wan", ref id, true);
            Assert.AreEqual(0, results);

        }

        [TestMethod]
        public void InsertTest2()
        {
            int id = 0;
            Director director = new Director
            {
                FirstName = "James",
                LastName ="Wan"
            };

            int results = DirectorManager.Insert(director, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void UpdateTest()
        {
            Director director = DirectorManager.LoadById(3);
            director.FirstName = "Test";
            int results = DirectorManager.Update(director, true);
            Assert.AreEqual(1, results);
        }

        [TestMethod]
        public void DeleteTest()
        {
            int results = DirectorManager.Delete(3, true);
            Assert.AreEqual(1, results);
        }


    }
}
