using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class PaymentTypePresenter
    {
        public List<Type_payment> GetPaymentTypes()
        {
            var types = new List<Type_payment>();
            var dbConn = new DatabaseConnectionString();

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("SELECT Type_payment_id, Name FROM Type_payment", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new Type_payment
                        {
                            Type_payment_id = (int)reader["Type_payment_id"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return types;
        }
    }
}
