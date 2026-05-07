using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Order
    {
        public int Order_id { get; set; }
        public int User_id { get; set; }
        public int Status_order_id { get; set; }
        public int Payment_id { get; set; }
        public int Worker_id { get; set; }
        public int Booking_id { get; set; }
        public DateTime Date { get; set; }
        public int Number { get; set; }
        public decimal General_sum { get; set; }

        public User User { get; set; }
        public Status_order Status_order { get; set; }
        public Payment Payment { get; set; }
        public Worker Worker { get; set; }
        public Booking Booking { get; set; }
    }
}
