using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class RolePresenter
    {

        public List<Role> GetRoles()
        {
            var roles = new List<Role>();
            var dbConn = new DatabaseConnectionString();

            using (var connection = new SqlConnection(dbConn.ConnectionString))
            {
                connection.Open();
                string query = "SELECT Role_id, Name FROM [Role] ORDER BY Name";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            Role_id = (int)reader["Role_id"],
                            Name = reader["Name"].ToString()
                        });
                    }
                }
            }

            return roles;
        }
    }
}
