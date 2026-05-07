using LiveCharts;
using PhotoCenter.Presenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhotoCenter.Pages
{
    /// <summary>
    /// Логика взаимодействия для RatingAnalyticsPage.xaml
    /// </summary>
    public partial class RatingAnalyticsPage : Page
    {
        public ChartValues<double> Ratings { get; set; }
        public List<string> Labels { get; set; }
        public List<ServiceRatingItem> PopularServices { get; set; }
        public List<string> HighlyRated { get; set; }
        public List<string> LowRated { get; set; }

        public RatingAnalyticsPage()
        {
            InitializeComponent();
            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            var presenter = new RatingAnalyticsPresenter();
            var (all, popular, high, low) = presenter.GetAnalyticsData();

            Ratings = new ChartValues<double>();
            Labels = new List<string>();
            foreach (var item in all)
            {
                Ratings.Add(item.AvgRating);
                Labels.Add(item.ServiceName);
            }

            PopularServices = popular;
            HighlyRated = high;
            LowRated = low;
        }



    }
}
