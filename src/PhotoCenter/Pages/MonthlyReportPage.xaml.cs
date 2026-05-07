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
    /// Логика взаимодействия для MonthlyReportPage.xaml
    /// </summary>
    public partial class MonthlyReportPage : Page
    {
        public MonthlyReportPage()
        {
            InitializeComponent();
            var presenter = new OrderPresenter();
            var report = presenter.GetMonthlyReport();
            DataContext = report;
        }

        private void BackButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
