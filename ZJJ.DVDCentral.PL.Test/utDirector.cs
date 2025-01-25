using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZJJ.DVDCentral.PL.Entities;

namespace ZJJ.DVDCentral.PL.Test

{
    [TestClass]
    public class utDirector
    {
     
            protected DVDCentralEntities dc;
            protected IDbContextTransaction transaction;


            [TestInitialize]
            public void Initialize()
            {
                dc = new DVDCentralEntities();
                transaction = dc.Database.BeginTransaction();
            }

            [TestCleanup]
            public void Cleanup()
            {
                transaction.Rollback();
                transaction.Dispose();
                dc = null;
            }


            [TestMethod]
            public void LoadTest()
            {

                Assert.AreEqual(3, dc.tblDirectors.Count());
            }

            [TestMethod]

            public void InsertTest()
            {



                //Make an entity
                tblDirector entity = new tblDirector();
                entity.FirstName = "Harold";
                entity.LastName = "Ramis";
                entity.Id = -99;

                //Add the entity to the database
                dc.tblDirectors.Add(entity);

                //Commit the changes
                int result = dc.SaveChanges();
                Assert.AreEqual(1, result);

            }

            [TestMethod]

            public void UpdateTest()
            {

                tblDirector entity = dc.tblDirectors.FirstOrDefault();

            //Change property values
            entity.FirstName = "Harold";
            entity.LastName = "Ramis";

            int result = dc.SaveChanges();
                Assert.IsTrue(result > 0);


            }


            [TestMethod]
            public void DeleteTest()
            {

                tblDirector entity = dc.tblDirectors.Where(e => e.Id == 2).FirstOrDefault();

                dc.tblDirectors.Remove(entity);
                int result = dc.SaveChanges();

                Assert.AreNotEqual(result, 0);


            }

            [TestMethod]
            public void LoadIdTest()
            {
                tblDirector entity = dc.tblDirectors.Where(entity => entity.Id == 2).FirstOrDefault();
                Assert.AreEqual(entity.Id, 2);
            }

        }
    
}
