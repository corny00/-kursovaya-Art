using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace PhotoCenter.Models
{
    public class LastOrderDateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is IEnumerable<Order> orders && orders.Any())
            {
                var last = orders.OrderByDescending(o => o.Date).FirstOrDefault();
                return last?.Date.ToString("dd.MM") ?? "-";
            }
            return "-";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)  => throw new NotImplementedException();
    }
}
