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
    /// Логика взаимодействия для StatisticPage.xaml
    /// </summary>
    public partial class StatisticPage : Page
    {
        public StatisticPage()
        {
            InitializeComponent();
            OrderPresenter loader = new OrderPresenter();
            var statistics = loader.LoadStatistics();
            while (statistics.Last_orders.Count < 3)
            {
                statistics.Last_orders.Add(new OrderDisplayPresenter
                {
                    Status_name = "—"
                });
            }

            DataContext = statistics;
        }

        private void ShowOrdersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void ReportMonthButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MonthlyReportPage());
        }
    }
}
