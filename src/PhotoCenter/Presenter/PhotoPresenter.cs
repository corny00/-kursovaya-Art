using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class PhotoPresenter
    {
        private readonly DatabaseConnectionString _dbConn = new DatabaseConnectionString();

        
        public List<PhotoViewModel> GetPhotosByUserId(int userId)
        {
            var photos = new List<PhotoViewModel>();

            string query = @"
    SELECT 
        i.Image_id,
        i.Data_image,
        s.[Name] AS ServiceName,
        st.[Name] AS StatusName,
        i.Upload_date AS UploadDate,
        i.IsViewed 
    FROM [Image] i
    INNER JOIN Image_in_order iio ON i.Image_id = iio.Image_id
    INNER JOIN [Order] o ON iio.Order_id = o.Order_id
    INNER JOIN Order_position op ON iio.Order_position_id = op.Order_position_id
    INNER JOIN [Service] s ON op.Service_id = s.Service_id
    INNER JOIN Status_image st ON i.Status_image_id = st.Status_image_id
    WHERE o.User_id = @UserId
    ORDER BY i.Upload_date DESC";

            using (var connection = new SqlConnection(_dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var imageData = reader["Data_image"] as byte[] ?? new byte[0];
                            photos.Add(new PhotoViewModel
                            {
                                ImageId = Convert.ToInt32(reader["Image_id"]),
                                ImageData = imageData,
                                ServiceName = reader["ServiceName"]?.ToString() ?? "Без названия",
                                StatusName = reader["StatusName"]?.ToString() ?? "Неизвестен",
                                UploadDate = reader["UploadDate"] is DateTime dt ? dt : DateTime.Now,
                                IsViewed = reader["IsViewed"] is bool viewed ? viewed : false
                            });
                        }
                    }
                }
            }
            return photos;
        }

       
        public List<ClientSummaryPresenter> GetClients()
        {
            return new UserPresenter().GetClientSummaryList();
        }

       
        public List<OrderSummary> GetProcessingOrdersByClientId(int clientId)
        {
            var orders = new List<OrderSummary>();
            string query = @"
                SELECT 
                    o.Order_id,
                    s.[Name] AS ServiceName,
                    o.[Date]
                FROM [Order] o
                INNER JOIN Order_position op ON o.Order_id = op.Order_id
                INNER JOIN [Service] s ON op.Service_id = s.Service_id
                WHERE o.User_id = @UserId
                  AND o.Status_order_id = 2 
                ORDER BY o.Date DESC";

            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", clientId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderSummary
                            {
                                Order_id = Convert.ToInt32(reader["Order_id"]),
                                ServiceName = reader["ServiceName"].ToString(),
                                Date = Convert.ToDateTime(reader["Date"])
                            });
                        }
                    }
                }
            }
            return orders;
        }

      
        public void SavePhotosToOrder(int orderId, List<PhotoFile> photos, int uploadedByUserId)
        {
            int statusReadyId = GetStatusImageIdByName("Готово");
            if (statusReadyId == -1)
                throw new InvalidOperationException("Статус 'Готово' не найден в базе данных.");

            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var photo in photos)
                        {
                        
                            string insertImageSql = @"
                                INSERT INTO [Image] (Name, Data_image, Upload_date, Update_date, User_id, Status_image_id, Type_image_id)
                                VALUES (@Name, @Data, GETDATE(), GETDATE(), @UploadedBy, @StatusId, 1); -- Type_image_id=1 (фото заказа)
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int imageId;
                            using (var cmd = new SqlCommand(insertImageSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Name", Path.GetFileName(photo.FileName));
                                cmd.Parameters.AddWithValue("@Data", photo.Data);
                                cmd.Parameters.AddWithValue("@UploadedBy", uploadedByUserId);
                                cmd.Parameters.AddWithValue("@StatusId", statusReadyId);
                                imageId = (int)cmd.ExecuteScalar();
                            }

                           
                            var (serviceId, positionId) = GetServiceAndPositionId(orderId, conn, transaction);

                         
                            string insertLinkSql = @"
                                INSERT INTO Image_in_order (Image_id, Order_id, Service_id, Order_position_id, Number_photocopies)
                                VALUES (@ImageId, @OrderId, @ServiceId, @PositionId, 1)";

                            using (var cmd = new SqlCommand(insertLinkSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ImageId", imageId);
                                cmd.Parameters.AddWithValue("@OrderId", orderId);
                                cmd.Parameters.AddWithValue("@ServiceId", serviceId);
                                cmd.Parameters.AddWithValue("@PositionId", positionId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        string updateOrderStatus = "UPDATE [Order] SET Status_order_id = 1 WHERE Order_id = @OrderId";
                        using (var cmd = new SqlCommand(updateOrderStatus, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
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


        private int GetStatusImageIdByName(string name)
        {
            string query = "SELECT Status_image_id FROM Status_image WHERE Name = @Name";
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }


        private (int ServiceId, int PositionId) GetServiceAndPositionId(int orderId, SqlConnection conn, SqlTransaction tran)
        {
            string query = @"
                SELECT TOP 1 Service_id, Order_position_id 
                FROM Order_position 
                WHERE Order_id = @OrderId";

            using (var cmd = new SqlCommand(query, conn, tran))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (
                            Convert.ToInt32(reader["Service_id"]),
                            Convert.ToInt32(reader["Order_position_id"])
                        );
                    }
                }
            }
            throw new InvalidOperationException($"Не найдена позиция заказа для Order_id = {orderId}");
        }

        public void MarkPhotosAsViewed(int userId)
        {
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
            UPDATE [Image] 
            SET IsViewed = 1 
            WHERE Image_id IN (
                SELECT i.Image_id
                FROM [Image] i
                INNER JOIN Image_in_order iio ON i.Image_id = iio.Image_id
                INNER JOIN [Order] o ON iio.Order_id = o.Order_id
                WHERE o.User_id = @UserId AND i.IsViewed = 0
            )", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetUnviewedPhotosCount(int userId)
        {
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
            SELECT COUNT(*)
            FROM [Image] i
            INNER JOIN Image_in_order iio ON i.Image_id = iio.Image_id
            INNER JOIN [Order] o ON iio.Order_id = o.Order_id
            WHERE o.User_id = @UserId AND i.IsViewed = 0", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }
    }


    public class PhotoFile
    {
        public string FileName { get; set; }
        public byte[] Data { get; set; }
    }

    public class OrderSummary
    {
        public int Order_id { get; set; }
        public string ServiceName { get; set; }
        public DateTime Date { get; set; }

        public string DisplayText => $"№{Order_id} | {ServiceName} | {Date:dd.MM.yyyy}";
    }

}

