using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class DatabaseConnectionString
    {
        public string ConnectionString;
        public DatabaseConnectionString()
        {
            ConnectionString = File.ReadAllText("connectionString.txt");
        }
    }
}
