using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class MonthlyReport
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalClients { get; set; }
        public string Period { get; set; }
        public List<OrderDisplayPresenter> Orders { get; set; } = new List<OrderDisplayPresenter>();
    }
}
