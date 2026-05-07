using PhotoCenter.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PhotoCenter.Presenter
{
    public class OrderDisplayPresenter
    {
        public int Order_id { get; set; }
        public int Number { get; set; }
        public string Client_name { get; set; }
        public string Client_phone { get; set; }   
        public string Client_email { get; set; }   
        public string Service_name { get; set; }
        public decimal General_sum { get; set; }
        public string Status_name { get; set; }
        public DateTime Date { get; set; }
        public int? Booking_id { get; set; }

        public string FullName => Client_name;

        public string LastOrderDate => Date.ToString("dd.MM");
        public string DisplayText
        {
            get
            {
                if (string.IsNullOrEmpty(Client_name) && Status_name == "—")
                    return "—";
                return $"{Number} {Client_name} — {Service_name} — {General_sum:F0}₽ — {Status_name}";
            }
        }


        public string ActionButtonText
        {
            get
            {
                if (Status_name == "Готово") return "Скачать";
                if (Status_name == "В работе") return "Отследить";
                if (Status_name == "Ожидает оплаты") return "Оплатить";
                return "Действие";
            }
        }

        public string PriceAndStatus => $"{General_sum:F0} ₽ • {Status_name}";

        public bool CanReview => Status_name == "Готово";
        public bool HasReview { get; set; }

        public Visibility ReviewButtonVisibility => CanReview ? Visibility.Visible : Visibility.Collapsed;

        public string ReviewToolTip => HasReview ? "Вы уже оценили эту услугу" : "Оценить услугу";

        public bool IsReviewEnabled => !HasReview;
    }


}
