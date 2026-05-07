using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Review
    {
        public int Review_id { get; set; }
        public int Order_id { get; set; }
        public int Service_id { get; set; }
        public int User_id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        // Для отображения
        public string ClientName { get; set; }
        public string ServiceName { get; set; }
    }
}
