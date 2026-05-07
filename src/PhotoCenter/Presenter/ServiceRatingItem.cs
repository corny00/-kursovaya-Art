using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    public class ServiceRatingItem
    {
        public string ServiceName { get; set; }
        public int OrderCount { get; set; }
        public double AvgRating { get; set; }
    }
}
