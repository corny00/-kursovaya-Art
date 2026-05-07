using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class PaymentPresenter
    {
        public Payment GetPaymentById(int paymentId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("SELECT Payment_id, Type_payment_id FROM Payment WHERE Payment_id = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", paymentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Payment
                            {
                                Payment_id = (int)reader["Payment_id"],
                                Type_payment_id = (int)reader["Type_payment_id"]
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
