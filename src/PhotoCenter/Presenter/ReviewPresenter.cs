using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class ReviewPresenter
    {
        private readonly DatabaseConnectionString _dbConn = new DatabaseConnectionString();

        public void AddReview(int orderId, int serviceId, int userId, int rating, string comment)
        {
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Review (Order_id, Service_id, User_id, Rating, Comment)
                    VALUES (@orderId, @serviceId, @userId, @rating, @comment)", conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@serviceId", serviceId);
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@rating", rating);
                    cmd.Parameters.AddWithValue("@comment", comment ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public (double averageRating, int reviewCount) GetServiceRating(int serviceId)
        {
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(AVG(CAST(Rating AS FLOAT)), 0) AS AvgRating,
                        COUNT(*) AS ReviewCount
                    FROM Review 
                    WHERE Service_id = @serviceId", conn))
                {
                    cmd.Parameters.AddWithValue("@serviceId", serviceId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                averageRating: Convert.ToDouble(reader["AvgRating"]),
                                reviewCount: Convert.ToInt32(reader["ReviewCount"])
                            );
                        }
                    }
                }
            }
            return (0, 0);
        }

        public List<Review> GetReviewsByService(int serviceId)
        {
            var reviews = new List<Review>();
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT r.*, u.Name + ' ' + u.Surname AS ClientName, s.Name AS ServiceName
                    FROM Review r
                    JOIN [User] u ON r.User_id = u.User_id
                    JOIN [Service] s ON r.Service_id = s.Service_id
                    WHERE r.Service_id = @serviceId
                    ORDER BY r.CreatedAt DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@serviceId", serviceId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reviews.Add(new Review
                            {
                                Review_id = Convert.ToInt32(reader["Review_id"]),
                                Rating = Convert.ToInt32(reader["Rating"]),
                                Comment = reader["Comment"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                ClientName = reader["ClientName"].ToString(),
                                ServiceName = reader["ServiceName"].ToString()
                            });
                        }
                    }
                }
            }
            return reviews;
        }
    }
}
