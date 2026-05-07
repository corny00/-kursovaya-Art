using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class OrderPresenter
    {
        public List<OrderDisplayPresenter> GetOrderDisplayList()
        {
            var orders = new List<OrderDisplayPresenter>();
            var dbConn = new DatabaseConnectionString();

            string query = @"
    SELECT 
        o.Order_id,
        o.Number, 
        u.Surname + ' ' + u.Name + ' ' + ISNULL(u.Patronymic, '') AS ClientName,
        ISNULL(s.Name, '—') AS ServiceName,
        o.General_sum,
        so.Name AS StatusName,
        o.Date
    FROM [Order] o
    INNER JOIN [User] u ON o.User_id = u.User_id
    LEFT JOIN Order_position op ON o.Order_id = op.Order_id        
    LEFT JOIN [Service] s ON op.Service_id = s.Service_id          
    INNER JOIN Status_order so ON o.Status_order_id = so.Status_order_id
    ORDER BY o.Date DESC";

            try
            {
                using (var connection = new SqlConnection(dbConn.ConnectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderDisplayPresenter
                            {
                                Order_id = Convert.ToInt32(reader["Order_id"]),
                                Number = Convert.ToInt32(reader["Number"]),
                                Client_name = reader["ClientName"] as string ?? "",
                                Service_name = reader["ServiceName"] as string ?? "",
                                General_sum = Convert.ToDecimal(reader["General_sum"]),
                                Status_name = reader["StatusName"] as string ?? "",
                                Date = Convert.ToDateTime(reader["Date"]),
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки заказов: {ex.Message}");
            }

            return orders;
        }

        public Order_position GetOrderPositionByOrderId(int orderId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT TOP 1 Order_position_id, Order_id, Service_id, Quantity, Unit_price, Sum_position
                    FROM Order_position
                    WHERE Order_id = @orderId", connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order_position
                            {
                                Order_position_id = (int)reader["Order_position_id"],
                                Order_id = (int)reader["Order_id"],
                                Service_id = (int)reader["Service_id"],
                                Quantity = (int)reader["Quantity"],
                                Unit_price = (decimal)reader["Unit_price"],
                                Sum_position = (decimal)reader["Sum_position"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        public void SaveOrder(Order order, int serviceId, int paymentTypeId)
        {
            if (order.Order_id > 0)
            {
                UpdateOrder(order, serviceId, paymentTypeId); 
            }
            else
            {
                InsertOrder(order, serviceId, paymentTypeId); 
            }
        }

        private void InsertOrder(Order order, int serviceId, int paymentTypeId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {

                        int paymentId;
                        using (var cmd = new SqlCommand(@"
                    INSERT INTO Payment (Number, Payment_sum, Date, Type_payment_id, Status_payment_id)
                    VALUES (@Number, @Payment_sum, @Date, @Type_payment_id, 1);
                    SELECT CAST(SCOPE_IDENTITY() as int);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Number", order.Number);
                            cmd.Parameters.AddWithValue("@Payment_sum", order.General_sum);
                            cmd.Parameters.AddWithValue("@Date", order.Date);
                            cmd.Parameters.AddWithValue("@Type_payment_id", paymentTypeId);
                            paymentId = (int)cmd.ExecuteScalar(); 
                        }


                        int orderId;
                        using (var cmd = new SqlCommand(@"
    INSERT INTO [Order] (User_id, Status_order_id, Payment_id, Worker_id, Booking_id, Date, Number, General_sum)
    VALUES (@User_id, @Status_order_id, @Payment_id, @Worker_id, @Booking_id, @Date, @Number, @General_sum);
    SELECT CAST(SCOPE_IDENTITY() as int);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@User_id", order.User_id);
                            cmd.Parameters.AddWithValue("@Status_order_id", order.Status_order_id);
                            cmd.Parameters.AddWithValue("@Payment_id", paymentId);
                            cmd.Parameters.AddWithValue("@Worker_id", (object)DBNull.Value);

                        
                            cmd.Parameters.AddWithValue("@Booking_id",
                                order.Booking_id > 0 ? (object)order.Booking_id : DBNull.Value);

                            cmd.Parameters.AddWithValue("@Date", order.Date);
                            cmd.Parameters.AddWithValue("@Number", order.Number);
                            cmd.Parameters.AddWithValue("@General_sum", order.General_sum);
                            orderId = (int)cmd.ExecuteScalar();
                        }

                        
                        using (var cmd = new SqlCommand(@"
                    INSERT INTO Order_position (Order_id, Service_id, Quantity, Unit_price, Sum_position)
                    VALUES (@Order_id, @Service_id, 1, @Unit_price, @Sum_position);", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", orderId); 
                            cmd.Parameters.AddWithValue("@Service_id", serviceId);
                            cmd.Parameters.AddWithValue("@Unit_price", order.General_sum);
                            cmd.Parameters.AddWithValue("@Sum_position", order.General_sum);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void UpdateOrder(Order order, int serviceId, int paymentTypeId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                     
                        using (var cmd = new SqlCommand(@"
                    UPDATE Payment 
                    SET Type_payment_id = @Type_payment_id
                    WHERE Payment_id = @Payment_id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Payment_id", order.Payment_id);
                            cmd.Parameters.AddWithValue("@Type_payment_id", paymentTypeId);
                            cmd.ExecuteNonQuery();
                        }

                      
                        using (var cmd = new SqlCommand(@"
                    UPDATE [Order] 
                    SET User_id = @User_id, 
                        Status_order_id = @Status_order_id,
                        Date = @Date,
                        General_sum = @General_sum
                    WHERE Order_id = @Order_id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", order.Order_id);
                            cmd.Parameters.AddWithValue("@User_id", order.User_id);
                            cmd.Parameters.AddWithValue("@Status_order_id", order.Status_order_id);
                            cmd.Parameters.AddWithValue("@Date", order.Date);
                            cmd.Parameters.AddWithValue("@General_sum", order.General_sum);
                            cmd.ExecuteNonQuery();
                        }

                   
                        using (var cmd = new SqlCommand(@"
                    UPDATE Order_position 
                    SET Service_id = @Service_id, 
                        Unit_price = @Unit_price,
                        Sum_position = @Sum_position
                    WHERE Order_id = @Order_id", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Order_id", order.Order_id);
                            cmd.Parameters.AddWithValue("@Service_id", serviceId);
                            cmd.Parameters.AddWithValue("@Unit_price", order.General_sum);
                            cmd.Parameters.AddWithValue("@Sum_position", order.General_sum);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public void DeleteOrder(int orderId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                     
                        using (var cmd = new SqlCommand("DELETE FROM Order_position WHERE Order_id = @orderId", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@orderId", orderId);
                            cmd.ExecuteNonQuery();
                        }

                 
                        using (var cmd = new SqlCommand("DELETE FROM [Order] WHERE Order_id = @orderId", connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@orderId", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        
        public StatisticPresenter LoadStatistics()
        {
           
            var presenter = new StatisticPresenter();
            var dbConn = new DatabaseConnectionString();

            string statsQuery = @"
                SELECT 
                    COUNT(*) AS NewOrders,
                    ISNULL(SUM(General_sum), 0) AS Revenue
                FROM [Order] 
                WHERE CAST([Date] AS DATE) = CAST(GETDATE() AS DATE)";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();

                using (var cmd = new SqlCommand(statsQuery, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        presenter.New_orders_today = Convert.ToInt32(reader["NewOrders"]);
                        presenter.Revenue_today = Convert.ToDecimal(reader["Revenue"]);
                    }
                }

                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(*) 
                    FROM Image 
                    WHERE CAST(Upload_date AS DATE) = CAST(GETDATE() AS DATE)", connection))
                {
                    presenter.Photos_uploaded_today = (int)cmd.ExecuteScalar();
                }

                using (var cmd = new SqlCommand(@"
                    SELECT COUNT(DISTINCT User_id) 
                    FROM [Order] 
                    WHERE CAST([Date] AS DATE) = CAST(GETDATE() AS DATE)", connection))
                {
                    presenter.New_clients_today = (int)cmd.ExecuteScalar();
                }

                using (var cmd = new SqlCommand(@"
                    SELECT TOP 3 
                        o.Number, 
                        u.Surname + ' ' + u.Name AS ClientName,
                        s.Name AS ServiceName,
                        o.General_sum,
                        so.Name AS StatusName,
                        o.Date
                    FROM [Order] o
                    JOIN [User] u ON o.User_id = u.User_id
                    JOIN Order_position op ON o.Order_id = op.Order_id
                    JOIN [Service] s ON op.Service_id = s.Service_id
                    JOIN Status_order so ON o.Status_order_id = so.Status_order_id
                    ORDER BY o.Date DESC", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        presenter.Last_orders.Add(new OrderDisplayPresenter
                        {
                            Number = Convert.ToInt32(reader["Number"]),
                            Client_name = reader["ClientName"] as string ?? "",
                            Service_name = reader["ServiceName"] as string ?? "",
                            General_sum = Convert.ToDecimal(reader["General_sum"]),
                            Status_name = reader["StatusName"] as string ?? "",
                            Date = Convert.ToDateTime(reader["Date"]),
                        });
                    }
                }

                return presenter;
            }

        }
        public Order GetFullOrderById(int orderId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(@"
            SELECT Order_id, User_id, Status_order_id, Payment_id, Worker_id, Booking_id, Date, Number, General_sum
            FROM [Order]
            WHERE Order_id = @OrderId", connection))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order
                            {
                                Order_id = Convert.ToInt32(reader["Order_id"]),
                                User_id = Convert.ToInt32(reader["User_id"]),
                                Status_order_id = Convert.ToInt32(reader["Status_order_id"]),
                                Payment_id = reader["Payment_id"] is DBNull ? 0 : Convert.ToInt32(reader["Payment_id"]),
                                Worker_id = reader["Worker_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Worker_id"]),
                                Booking_id = reader["Booking_id"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Booking_id"]),
                                Date = Convert.ToDateTime(reader["Date"]),
                                Number = Convert.ToInt32(reader["Number"]),
                                General_sum = Convert.ToDecimal(reader["General_sum"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<OrderDisplayPresenter> GetOrdersForUser(int userId)
        {
            var orders = new List<OrderDisplayPresenter>();
            var dbConn = new DatabaseConnectionString();

            string query = @"
        SELECT 
            o.Order_id,
            o.Number, 
            u.Name AS ClientName,
            s.Name AS ServiceName,
            o.General_sum,
            so.Name AS StatusName,
            o.Date,
            o.Booking_id,
            CASE WHEN r.Review_id IS NOT NULL THEN 1 ELSE 0 END AS HasReview
        FROM [Order] o
        JOIN [User] u ON o.User_id = u.User_id
        JOIN Order_position op ON o.Order_id = op.Order_id
        JOIN [Service] s ON op.Service_id = s.Service_id
        JOIN Status_order so ON o.Status_order_id = so.Status_order_id
        LEFT JOIN Review r ON o.Order_id = r.Order_id AND r.User_id = @UserId
        WHERE o.User_id = @UserId
        ORDER BY o.Date DESC";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderDisplayPresenter
                            {
                                Order_id = Convert.ToInt32(reader["Order_id"]),
                                Number = Convert.ToInt32(reader["Number"]),
                                Client_name = reader["ClientName"] as string ?? "",
                                Service_name = reader["ServiceName"] as string ?? "",
                                General_sum = Convert.ToDecimal(reader["General_sum"]),
                                Status_name = reader["StatusName"] as string ?? "",
                                Date = Convert.ToDateTime(reader["Date"]),
                                Booking_id = reader["Booking_id"] == DBNull.Value
                                    ? null
                                    : (int?)Convert.ToInt32(reader["Booking_id"]),
                                HasReview = Convert.ToBoolean(reader["HasReview"]) // ← новое
                            });
                        }
                    }
                }
            }

            return orders;
        }
        public MonthlyReport GetMonthlyReport()
        {
            var report = new MonthlyReport();
            var dbConn = new DatabaseConnectionString();

          
            DateTime startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            report.Period = $"{startDate:dd.MM.yyyy} – {endDate:dd.MM.yyyy}";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();

               
                using (var cmd = new SqlCommand(@"
            SELECT 
                COUNT(*) AS TotalOrders,
                ISNULL(SUM(General_sum), 0) AS TotalRevenue,
                COUNT(DISTINCT User_id) AS TotalClients
            FROM [Order]
            WHERE Date >= @StartDate AND Date <= @EndDate", connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            report.TotalOrders = Convert.ToInt32(reader["TotalOrders"]);
                            report.TotalRevenue = Convert.ToDecimal(reader["TotalRevenue"]);
                            report.TotalClients = Convert.ToInt32(reader["TotalClients"]);
                        }
                    }
                }

               
                using (var cmd = new SqlCommand(@"
            SELECT TOP 20
                o.Number, 
                u.Surname + ' ' + u.Name AS ClientName,
                s.Name AS ServiceName,
                o.General_sum,
                so.Name AS StatusName,
                o.Date
            FROM [Order] o
            JOIN [User] u ON o.User_id = u.User_id
            JOIN Order_position op ON o.Order_id = op.Order_id
            JOIN [Service] s ON op.Service_id = s.Service_id
            JOIN Status_order so ON o.Status_order_id = so.Status_order_id
            WHERE o.Date >= @StartDate AND o.Date <= @EndDate
            ORDER BY o.Date DESC", connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            report.Orders.Add(new OrderDisplayPresenter
                            {
                                Number = Convert.ToInt32(reader["Number"]),
                                Client_name = reader["ClientName"] as string ?? "",
                                Service_name = reader["ServiceName"] as string ?? "",
                                General_sum = Convert.ToDecimal(reader["General_sum"]),
                                Status_name = reader["StatusName"] as string ?? "",
                                Date = Convert.ToDateTime(reader["Date"])
                            });
                        }
                    }
                }
            }

            return report;
        }

        public List<Status_order> GetOrderStatuses()
        {
            var statuses = new List<Status_order>();
            var dbConn = new DatabaseConnectionString();
            string query = "SELECT Status_order_id, Name FROM Status_order ORDER BY Name";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        statuses.Add(new Status_order
                        {
                            Status_order_id = Convert.ToInt32(reader["Status_order_id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return statuses;
        }
    }
}
