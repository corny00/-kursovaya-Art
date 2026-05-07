using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class RatingAnalyticsPresenter
    {
        private readonly DatabaseConnectionString _dbConn = new DatabaseConnectionString();

        public (List<ServiceRatingItem> allRatings,
                List<ServiceRatingItem> popular,
                List<string> highlyRated,
                List<string> lowRated) GetAnalyticsData()
        {
            var allRatings = new List<ServiceRatingItem>();
            var highlyRated = new List<string>();
            var lowRated = new List<string>();

            string query = @"
                SELECT 
                    s.Name AS ServiceName,
                    COUNT(o.Order_id) AS OrderCount,
                    ISNULL(AVG(CAST(r.Rating AS FLOAT)), 0) AS AvgRating
                FROM Service s
                LEFT JOIN Order_position op ON s.Service_id = op.Service_id
                LEFT JOIN [Order] o ON op.Order_id = o.Order_id
                LEFT JOIN Review r ON o.Order_id = r.Order_id
                GROUP BY s.Service_id, s.Name";

            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new ServiceRatingItem
                        {
                            ServiceName = reader["ServiceName"].ToString(),
                            OrderCount = Convert.ToInt32(reader["OrderCount"]),
                            AvgRating = Convert.ToDouble(reader["AvgRating"])
                        };

                        allRatings.Add(item);

                        if (item.AvgRating >= 4.8 && item.OrderCount > 0)
                            highlyRated.Add(item.ServiceName);

                        if (item.AvgRating <= 3.0 && item.OrderCount > 0)
                            lowRated.Add(item.ServiceName);
                    }
                }
            }

            var popular = allRatings
                .Where(s => s.OrderCount > 0)
                .OrderByDescending(s => s.OrderCount)
                .Take(5)
                .ToList();

            return (allRatings, popular, highlyRated, lowRated);
        }
    }
}
