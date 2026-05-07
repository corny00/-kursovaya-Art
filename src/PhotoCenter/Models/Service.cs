using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    public class Service
    {
        public int Service_id { get; set; }
        public string Name { get; set; }
        public int Cost { get; set; }
        public string Describe { get; set; }
        public int Category_service_id { get; set; }
        public int Type_service_id { get; set; }

        public Category_service Category_service { get; set; }
        public Type_service Type_service { get; set; }

        public string DisplayName => $"{Name} — {Cost}₽";

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        // Вычисляемое свойство для отображения
        public string RatingText => ReviewCount > 0
            ? $"{AverageRating:F1} ⭐ ({ReviewCount})"
            : "—";
    }
}

