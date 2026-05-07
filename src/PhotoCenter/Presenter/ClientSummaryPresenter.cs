using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class ClientSummaryPresenter
    {
        public int User_id { get; set; }
        public string FullName { get; set; } 
        public string Phone { get; set; }
        public string Email { get; set; }
        public int OrderCount { get; set; }
        public string LastOrderDate { get; set; }
    }
}
