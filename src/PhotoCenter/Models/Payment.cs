using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Payment
    {
        public int Payment_id { get; set; }
        public int Number { get; set; }
        public decimal Payment_sum { get; set; }
        public DateTime Date { get; set; }
        public int Type_payment_id { get; set; }
        public int Status_payment_id { get; set; }

        public Type_payment Type_payment { get; set; }
        public Status_payment Status_payment { get; set; }
    }
}
