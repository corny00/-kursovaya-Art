using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class CategoryPresenter
    {
        public List<Category_service> GetCategories()
        {
            var list = new List<Category_service>();
            var dbConn = new DatabaseConnectionString();
            using (var conn = new SqlConnection(dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Category_service_id, Name FROM Category_service", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Category_service
                        {
                            Category_service_id = Convert.ToInt32(reader["Category_service_id"]),
                            Name = reader["Name"] as string ?? ""
                        });
                    }
                }
            }
            return list;
        }
    }
}
