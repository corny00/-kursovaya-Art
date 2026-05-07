using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class SqlExecuteQuery
    {
        public SqlExecuteQuery()
        {
        }
        public SqlExecuteQuery(string sql)
        {
            ExecuteQuery(sql);
        }
        public void ExecuteQuery(string sql)
        {
            DatabaseConnectionString DatabaseConnectionString = new DatabaseConnectionString();
            using (SqlConnection connection = new SqlConnection(DatabaseConnectionString.ConnectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(sql, connection);
                command.ExecuteNonQuery();
                connection.Close();
            }
        }
    }
}
