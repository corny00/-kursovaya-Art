using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Order_position
    {
        public int Order_position_id { get; set; }
        public int Order_id { get; set; }
        public int Service_id { get; set; }
        public int Quantity { get; set; }
        public decimal Unit_price { get; set; }
        public decimal Sum_position { get; set; }

        public Order Order { get; set; }
        public Service Service { get; set; }
    }
}
