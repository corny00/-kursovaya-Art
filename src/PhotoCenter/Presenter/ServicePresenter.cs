using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class ServicePresenter
    {
        private readonly DatabaseConnectionString _dbConn = new DatabaseConnectionString();
        public List<Service> Services { get; private set; } = new List<Service>();

        public ServicePresenter()
        {
            LoadServices();
        }

        private void LoadServices()
        {
            Services.Clear();
            string query = @"
        SELECT 
            s.Service_id, s.Name, s.Cost, s.Describe, 
            s.Category_service_id, s.Type_service_id,
            c.Name AS CategoryName,
            t.Name AS TypeName
        FROM [Service] s
        LEFT JOIN Category_service c ON s.Category_service_id = c.Category_service_id
        LEFT JOIN Type_service t ON s.Type_service_id = t.Type_service_id";

            using (var connection = new SqlConnection(_dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var category = reader["CategoryName"] != DBNull.Value
                            ? new Category_service
                            {
                                Category_service_id = Convert.ToInt32(reader["Category_service_id"]),
                                Name = reader["CategoryName"].ToString()
                            }
                            : null;

                        var type = reader["TypeName"] != DBNull.Value
                            ? new Type_service
                            {
                                Type_service_id = Convert.ToInt32(reader["Type_service_id"]),
                                Name = reader["TypeName"].ToString()
                            }
                            : null;

                        Services.Add(new Service
                        {
                            Service_id = Convert.ToInt32(reader["Service_id"]),
                            Name = reader["Name"].ToString(),
                            Cost = Convert.ToInt32(reader["Cost"]), 
                            Describe = reader["Describe"].ToString(),
                            Category_service_id = Convert.ToInt32(reader["Category_service_id"]),
                            Type_service_id = Convert.ToInt32(reader["Type_service_id"]),
                            Category_service = category,
                            Type_service = type
                        });
                    }
                }
            }
        }

        public void DeleteService(int serviceId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("DELETE FROM [Service] WHERE Service_id = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", serviceId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadServices();
        }

        public void SaveService(Service service)
        {
            if (service.Service_id > 0)
            {
                UpdateService(service);
            }
            else
            {
                InsertService(service);
            }
        }

        private void InsertService(Service service)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                string insertQuery = @"
                    INSERT INTO [Service] (Name, Cost, Describe, Category_service_id, Type_service_id)
                    VALUES (@Name, @Cost, @Describe, @Category_service_id, @Type_service_id)";

                using (var cmd = new SqlCommand(insertQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", service.Name ?? "");
                    cmd.Parameters.AddWithValue("@Cost", service.Cost);
                    cmd.Parameters.AddWithValue("@Describe", service.Describe ?? "");
                    cmd.Parameters.AddWithValue("@Category_service_id", service.Category_service_id);
                    cmd.Parameters.AddWithValue("@Type_service_id", service.Type_service_id);
                    cmd.ExecuteNonQuery();
                }
                LoadServices();
            }
        }

        private void UpdateService(Service service)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                string updateQuery = @"
                    UPDATE [Service] 
                    SET Name = @Name, 
                        Cost = @Cost, 
                        Describe = @Describe, 
                        Category_service_id = @Category_service_id, 
                        Type_service_id = @Type_service_id
                    WHERE Service_id = @Service_id";

                using (var cmd = new SqlCommand(updateQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@Service_id", service.Service_id);
                    cmd.Parameters.AddWithValue("@Name", service.Name ?? "");
                    cmd.Parameters.AddWithValue("@Cost", service.Cost);
                    cmd.Parameters.AddWithValue("@Describe", service.Describe ?? "");
                    cmd.Parameters.AddWithValue("@Category_service_id", service.Category_service_id);
                    cmd.Parameters.AddWithValue("@Type_service_id", service.Type_service_id);
                    cmd.ExecuteNonQuery();
                }
                LoadServices();
            }
        }

       


        public List<Category_service> GetCategories()
        {
            var categories = new List<Category_service>();
            string query = "SELECT Category_service_id, Name FROM Category_service ORDER BY Name";
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category_service
                        {
                            Category_service_id = Convert.ToInt32(reader["Category_service_id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return categories;
        }

 
        public List<Type_service> GetTypeServices()
        {
            var types = new List<Type_service>();
            string query = "SELECT Type_service_id, Name FROM Type_service ORDER BY Name";
            using (var conn = new SqlConnection(_dbConn.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new Type_service
                        {
                            Type_service_id = Convert.ToInt32(reader["Type_service_id"]),
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return types;
        }
    }
}
