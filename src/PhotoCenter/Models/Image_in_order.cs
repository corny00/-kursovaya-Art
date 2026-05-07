using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    internal class Image_in_order
    {
        public int Image_in_order_id { get; set; }
        public int Image_id { get; set; }
        public int Order_id { get; set; }
        public int Service_id { get; set; }
        public int Order_position_id { get; set; }
        public int Number_photocopies { get; set; }

        public Image Image { get; set; }
        public Order Order { get; set; }
        public Service Service { get; set; }
        public Order_position Order_position { get; set; }
    }
}
