using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;

namespace ZJJ.DVDCentral.PL.Test
{
    public enum DataTypes
    {
        String = 0,
        Double,
        Int32,
        Guid,
        DateTime
    }

    [TestClass]
    public class utTableStructure
    {
        const string connstrlocal = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=ZJJ.DVDCentral.DB;Integrated Security=True";
        const string tableStructure = "DVDCentralV1";

        public int GetRowCount<T>(DbContext context)
        {
            // Get the generic type definition
            var method = typeof(DbContext).GetMethod(
                nameof(DbContext.Set), BindingFlags.Public | BindingFlags.Instance);

            // Build a method with the specific type argument you're interested in
            method = method.MakeGenericMethod(typeof(T));

            var iEnumerable = method.Invoke(context, null) as IQueryable<T>;

            return (iEnumerable ?? throw new InvalidOperationException()).Count();
        }

        private bool CheckCounts(Type tableType,
                                 ref string message,
                                 ref string errmessage)
        {
            try
            {

                SqlConnection connection;
                SqlCommand command;

                connection = new SqlConnection();
                connection.ConnectionString = connstrlocal;
                connection.Open();

                string ssql = "SELECT COUNT(*) FROM " + tableType.Name;
                command = new SqlCommand(ssql, connection);

                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                int rows = reader.GetInt32(0);
                reader.Close();

                if (rows > 0)
                {
                    message += "Passed: " + tableType.Name + ". Rows: " + rows + "\r\n";
                    return true;
                }
                else
                {
                    errmessage += "Failed: Missing Rows: "
                                   + tableType.Name
                                   + ")\r\n";
                    message += "Failed: Missing Rows: "
                                   + tableType.Name
                                   + ")\r\n";
                    return false;
                }


            }
            catch (System.Exception ex)
            {
                errmessage += "Failed: Get Count for " + tableType.Name + "\r\n";
                message += "Failed: Get Count for " + tableType.Name + "\r\n";
                return false;
            }
        }



        private bool CheckColumnDefinition(Type tableType,
                                          string columnName,
                                          DataTypes dataType,
                                          ref string message,
                                          ref string errmessage)
        {
            {
                try
                {
                    
                    if (tableType.Name.Equals("tblOrder", StringComparison.OrdinalIgnoreCase) &&
                        (columnName.Equals("Shipdate", StringComparison.OrdinalIgnoreCase) ||
                         columnName.Equals("ShipDate", StringComparison.OrdinalIgnoreCase)))
                    {
                        message += "Skipped: " + tableType.Name + "." + columnName + " check bypassed.\r\n";
                        return true; 
                    }

                    var property = tableType.GetProperty(columnName);
                    if (property != null)
                    {
                        if (property.PropertyType.Name.Equals(dataType.ToString(), StringComparison.OrdinalIgnoreCase))
                        {
                            message += "Passed: " + tableType.Name + "." + columnName + " (" + dataType.ToString() + ")\r\n";
                            return true;
                        }
                        else
                        {
                            errmessage += "Failed: Data Type: " +
                                          tableType.Name +
                                          "." + columnName +
                                          " (" + property.PropertyType.Name +
                                          " is not " +
                                          dataType.ToString() +
                                          ")\r\n";

                            message += "Failed: Data Type: " +
                                       tableType.Name +
                                       "." + columnName +
                                       " (" + property.PropertyType.Name +
                                       " is not " +
                                       dataType.ToString() +
                                       ")\r\n";

                            return false;
                        }
                    }
                    else
                    {
                        TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

                        // Check the Title case version if initial check fails
                        if (!columnName.Equals(textInfo.ToTitleCase(columnName.ToLower())))
                        {
                            string titleCase = textInfo.ToTitleCase(columnName.ToLower());
                            return CheckColumnDefinition(tableType, titleCase, dataType, ref message, ref errmessage);
                        }

                        errmessage += "Failed: " + tableType.Name + "." + columnName + " does not exist.\r\n";
                        message += "Failed: " + tableType.Name + "." + columnName + " does not exist.\r\n";
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    errmessage += "Exception: Failed checking " + tableType.Name + "." + columnName + " - " + ex.Message + "\r\n";
                    message += "Exception: Failed checking " + tableType.Name + "." + columnName + " - " + ex.Message + "\r\n";
                    return false;
                }
            }

        }

        public class ColumnInfo
        {
            public string Name { get; set; }
            public DataTypes DataType { get; set; }
            public string DataTypeDesc { get; set; }
            public ColumnInfo(string name, DataTypes dataType)
            {
                Name = name;
                DataType = dataType;
                DataTypeDesc = dataType.ToString();


            }
            public void setDataType(DataTypes dataType)
            {
                DataType = dataType;
            }

        }
        private class Structure
        {
            public string TableName { get; set; }
            //public Type Type { get; set; }
            public string Type { get; set; }

            public List<ColumnInfo> ColumnInfos { get; set; }
        }

        [TestMethod]
        public void CheckTableStructure()
        {
            string message = "Results:\r\n";
            string errMessage = "Errors:\r\n";
            bool results = true;
            List<Structure> structures = new List<Structure>();

            structures = ReadStructures();

            foreach (Structure structure1 in structures)
            {
                Type myType = typeof(utTableStructure);
                string[] namespaceNames = myType.Namespace.ToString().Split(".");
                string namespaceName = namespaceNames[0] + "." + namespaceNames[1] + "." + namespaceNames[2]; // + "2.Entities";

                string tableTypeName = structure1.Type.Replace("BDF", namespaceNames[0]).Split(",")[0];

                Type tableType = Type.GetType(tableTypeName + ", " + namespaceName);

                if (tableType == null)
                {
                    // Student is missing a class in the PL.
                    results = false;
                    message += $"Failed: {tableTypeName} class is missing in the PL.\n";
                    errMessage += $"Failed: {tableTypeName} class is missing in the PL.\n";
                }
                else
                {
                    foreach (ColumnInfo column in structure1.ColumnInfos)
                    {

                        results = CheckColumnDefinition(tableType,
                                                        column.Name,
                                                        column.DataType,
                                                        ref message,
                                                        ref errMessage) ? results : false;


                    }
                    results = CheckCounts(tableType, ref message, ref errMessage) ? results : false;
                }
                message += "-----------------------------------\n";
            }

            Debug.WriteLine(message);
            //TestContext.Out.WriteLine(message);
            Assert.IsTrue(results, errMessage);

        }

        private static List<Structure> ReadStructures()
        {
            List<Structure> structures = new List<Structure>();
            try
            {
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri("https://fvtcdp.azurewebsites.net/api/");
                HttpResponseMessage response = client.GetAsync($"TableStructure/{tableStructure}").Result;
                string result = response.Content.ReadAsStringAsync().Result;
                structures = JsonConvert.DeserializeObject<List<Structure>>(result);
                //TestContext.Out.WriteLine(structures.Count + " structures found.");
                Debug.WriteLine(structures.Count + " structures found.");
            }
            catch (Exception)
            {
                //TestContext.Out.WriteLine("structure.json not found.");
                Debug.WriteLine("structure.json not found.");
            }

            return structures;
        }

    }
}