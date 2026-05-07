using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class StatisticPresenter
    {
        public int New_orders_today { get; set; }
        public decimal Revenue_today { get; set; }
        public int New_clients_today { get; set; }
        public int Photos_uploaded_today { get; set; }
        public List<OrderDisplayPresenter> Last_orders { get; set; } = new List<OrderDisplayPresenter>();
    }
}
