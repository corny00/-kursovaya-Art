using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class TypePresenter
    {
        public List<Type_service> GetTypes()
        {
            var list = new List<Type_service>();
            var dbConn = new DatabaseConnectionString();
            using (var conn = new SqlConnection(dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Type_service_id, Name FROM Type_service", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Type_service
                        {
                            Type_service_id = Convert.ToInt32(reader["Type_service_id"]),
                            Name = reader["Name"] as string ?? ""
                        });
                    }
                }
            }
            return list;
        }
    }
}
