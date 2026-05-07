using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class UserPresenter
    {
        public List<User> Users { get; private set; } = new List<User>();

        public UserPresenter()
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();
            var dbConn = new DatabaseConnectionString();
            string query = @"
                SELECT 
                    u.User_id, u.Name, u.Surname, u.Patronymic, u.Phone, u.Role_id,
                    a.Login, a.Password
                FROM [User] u
                LEFT JOIN Authorization_data a ON u.User_id = a.User_id";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var authData = reader["Login"] != DBNull.Value || reader["Password"] != DBNull.Value
                            ? new Authorization_data
                            {
                                User_id = Convert.ToInt32(reader["User_id"]),
                                Login = reader["Login"] as string ?? "",
                                Password = reader["Password"] as string ?? ""
                            }
                            : null;

                        var user = new User
                        {
                            User_id = Convert.ToInt32(reader["User_id"]),
                            Name = reader["Name"] as string ?? "",
                            Surname = reader["Surname"] as string ?? "",
                            Patronymic = reader["Patronymic"] as string ?? "",
                            Phone = reader["Phone"] as string ?? "",
                            Role_id = reader["Role_id"] is int role ? role : 0,
                            Authorization_data = authData
                        };

                        Users.Add(user);
                    }
                }
            }
        }

        public User Authorize(string login, string password)
        {
            return Users.Find(u =>
                u.Authorization_data != null &&
                u.Authorization_data.Login == login &&
                u.Authorization_data.Password == password);
        }

        public void DeleteUser(int userId)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand("DELETE FROM Authorization_data WHERE User_id = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = new SqlCommand("DELETE FROM [User] WHERE User_id = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
            LoadUsers();
        }

        public void SaveUser(User user)
        {
            if (user.User_id > 0)
            {
                UpdateUser(user);
            }
            else
            {
                InsertUser(user);
            }
        }

        private void InsertUser(User user)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                      
                        int newUserId;
                        string insertUser = @"
                            INSERT INTO [User] (Name, Surname, Patronymic, Phone, Role_id)
                            VALUES (@Name, @Surname, @Patronymic, @Phone, @Role_id);
                            SELECT CAST(SCOPE_IDENTITY() as int);";

                        using (var cmd = new SqlCommand(insertUser, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Name", user.Name ?? "");
                            cmd.Parameters.AddWithValue("@Surname", user.Surname ?? "");
                            cmd.Parameters.AddWithValue("@Patronymic", user.Patronymic ?? "");
                            cmd.Parameters.AddWithValue("@Phone", user.Phone ?? "");
                            cmd.Parameters.AddWithValue("@Role_id", user.Role_id);

                            newUserId = (int)cmd.ExecuteScalar(); 
                        }

                        
                        if (user.Authorization_data != null)
                        {
                            string insertAuth = @"
        SET IDENTITY_INSERT Authorization_data ON;
        INSERT INTO Authorization_data (User_id, Login, Password)
        VALUES (@User_id, @Login, @Password);
        SET IDENTITY_INSERT Authorization_data OFF;";

                            using (var cmd = new SqlCommand(insertAuth, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@User_id", newUserId);
                                cmd.Parameters.AddWithValue("@Login", user.Authorization_data.Login ?? "");
                                cmd.Parameters.AddWithValue("@Password", user.Authorization_data.Password ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        LoadUsers();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private void UpdateUser(User user)
        {
            var dbConn = new DatabaseConnectionString();
            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateUser = @"
                            UPDATE [User] 
                            SET Name = @Name, Surname = @Surname, Patronymic = @Patronymic, 
                                Phone = @Phone, Role_id = @Role_id
                            WHERE User_id = @User_id";

                        using (var cmd = new SqlCommand(updateUser, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@User_id", user.User_id);
                            cmd.Parameters.AddWithValue("@Name", user.Name ?? "");
                            cmd.Parameters.AddWithValue("@Surname", user.Surname ?? "");
                            cmd.Parameters.AddWithValue("@Patronymic", user.Patronymic ?? "");
                            cmd.Parameters.AddWithValue("@Phone", user.Phone ?? "");
                            cmd.Parameters.AddWithValue("@Role_id", user.Role_id);
                            cmd.ExecuteNonQuery();
                        }

                        if (user.Authorization_data != null)
                        {
                            string updateAuth = @"
                                UPDATE Authorization_data 
                                SET Login = @Login, Password = @Password
                                WHERE User_id = @User_id";

                            using (var cmd = new SqlCommand(updateAuth, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@User_id", user.User_id);
                                cmd.Parameters.AddWithValue("@Login", user.Authorization_data.Login ?? "");
                                cmd.Parameters.AddWithValue("@Password", user.Authorization_data.Password ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        LoadUsers();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

        }
        public List<ClientSummaryPresenter> GetClientSummaryList()
        {
            var clients = new List<ClientSummaryPresenter>();
            var dbConn = new DatabaseConnectionString();

            string query = @"
    SELECT 
        u.User_id, 
        ISNULL(u.Surname, '') + ' ' + ISNULL(u.Name, '') + ' ' + ISNULL(u.Patronymic, '') AS FullName,
        u.Phone,
        a.Login AS Email,
        COUNT(o.Order_id) AS OrderCount,
        MAX(o.Date) AS LastOrderDate
    FROM [User] u
    LEFT JOIN Authorization_data a ON u.User_id = a.User_id
    LEFT JOIN [Order] o ON u.User_id = o.User_id
    WHERE u.Role_id = 1
    GROUP BY u.User_id, u.Surname, u.Name, u.Patronymic, u.Phone, a.Login";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var lastOrder = reader["LastOrderDate"] as DateTime?;
                        clients.Add(new ClientSummaryPresenter
                        {
                            User_id = Convert.ToInt32(reader["User_id"]),
                            FullName = reader["FullName"] as string ?? "",
                            Phone = reader["Phone"] as string ?? "",
                            Email = reader["Email"] as string ?? "",
                            OrderCount = Convert.ToInt32(reader["OrderCount"]),
                            LastOrderDate = lastOrder?.ToString("dd.MM.yyyy") ?? "-"
                        });
                    }
                }
            }
            return clients;
        }

        public User GetUserById(int userId)
        {
            var dbConn = new DatabaseConnectionString();
            string query = @"
        SELECT 
            u.User_id, u.Name, u.Surname, u.Patronymic, u.Phone, u.Role_id,
            a.Login, a.Password
        FROM [User] u
        LEFT JOIN Authorization_data a ON u.User_id = a.User_id
        WHERE u.User_id = @UserId";

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var authData = reader["Login"] != DBNull.Value || reader["Password"] != DBNull.Value
                                ? new Authorization_data
                                {
                                    User_id = Convert.ToInt32(reader["User_id"]),
                                    Login = reader["Login"] as string ?? "",
                                    Password = reader["Password"] as string ?? ""
                                }
                                : null;

                            return new User
                            {
                                User_id = Convert.ToInt32(reader["User_id"]),
                                Name = reader["Name"] as string ?? "",
                                Surname = reader["Surname"] as string ?? "",
                                Patronymic = reader["Patronymic"] as string ?? "",
                                Phone = reader["Phone"] as string ?? "",
                                Role_id = reader["Role_id"] is int role ? role : 0,
                                Authorization_data = authData
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}
