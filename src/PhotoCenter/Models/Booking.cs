using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Booking
    {
        public int Booking_id { get; set; }
        public DateTime Date_booking { get; set; }
        public DateTime End_date_booking { get; set; }
        public int User_id { get; set; }
        public int Status_booking_id { get; set; }

        public User User { get; set; }
        public Status_booking Status_booking { get; set; }
    }
}
