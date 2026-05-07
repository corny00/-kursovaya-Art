using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class User
    {
        public int User_id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronymic { get; set; }
        public string Phone { get; set; }
        public int Role_id { get; set; }


        public Role Role { get; set; }
        public Authorization_data Authorization_data { get; set; }
    }
}
