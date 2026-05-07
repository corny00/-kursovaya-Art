using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Authorization_data
    {
        public int User_id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }


        public User User { get; set; }
    }
}
