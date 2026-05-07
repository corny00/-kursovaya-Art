using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class BookingPresenter
    {
        public int CreateBooking(int userId, DateTime startDate, DateTime endDate, int statusId)
        {
            var dbConn = new DatabaseConnectionString();
            string query = @"
                INSERT INTO Booking (Date_booking, End_date_booking, User_id, Status_booking_id)
                VALUES (@StartDate, @EndDate, @UserId, @StatusId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StartDate", startDate);
                    command.Parameters.AddWithValue("@EndDate", endDate);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@StatusId", statusId);
                    var result = command.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        public bool IsSlotOccupied(DateTime start, DateTime end)
        {
            var dbConn = new DatabaseConnectionString();
            string query = @"
                SELECT COUNT(*) 
                FROM Booking 
                WHERE Status_booking_id IN (1, 2)
                  AND Date_booking < @End 
                  AND End_date_booking > @Start";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Start", start);
                    command.Parameters.AddWithValue("@End", end);
                    return (int)command.ExecuteScalar() > 0;
                }
            }
        }
    }
}
