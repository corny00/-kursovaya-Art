using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class StatusOrderPresenter
    {
        public List<Status_order> GetStatuses()
        {
            var statuses = new List<Status_order>();
            var dbConn = new DatabaseConnectionString();
            using (var conn = new SqlConnection(dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT Status_order_id, Name FROM Status_order", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        statuses.Add(new Status_order
                        {
                            Status_order_id = (int)reader["Status_order_id"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return statuses;
        }
    }
}
