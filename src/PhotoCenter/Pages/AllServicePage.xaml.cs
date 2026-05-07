using PhotoCenter.Models;
using PhotoCenter.Presenter;
using PhotoCenter.Windows;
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
    /// Логика взаимодействия для AllServicePage.xaml
    /// </summary>
    public partial class AllServicePage : Page
    {
        public List<CategoryGroup> Categories { get; set; }

        public AllServicePage()
        {
            InitializeComponent();
            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            var servicePresenter = new ServicePresenter();
            var reviewPresenter = new ReviewPresenter(); 

            var allServices = servicePresenter.Services;

            foreach (var service in allServices)
            {
                var (avg, count) = reviewPresenter.GetServiceRating(service.Service_id);
                service.AverageRating = avg;
                service.ReviewCount = count;
            }

            Categories = allServices
                .GroupBy(s => s.Category_service?.Name ?? "Без категории")
                .Select(g => new CategoryGroup
                {
                    Name = g.Key,
                    Services = g.ToList()
                })
                .ToList();

            while (Categories.Count < 3)
            {
                Categories.Add(new CategoryGroup { Name = "—", Services = new List<Service>() });
            }
        }
        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if(AppState.CurrentUser == null)
            {
                MessageBox.Show("Вы должны авторизоваться перед тем как заказать услугу");
                return;
            }

            if ((sender as FrameworkElement)?.DataContext is Service service)
            {
                NavigationService.Navigate(new BookingSelectionPage(service));
            }
        }

        private void RatingText_Click(object sender, MouseButtonEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is int serviceId)
            {
                var reviewPresenter = new ReviewPresenter();
                var reviews = reviewPresenter.GetReviewsByService(serviceId);
                var (avg, count) = reviewPresenter.GetServiceRating(serviceId);

                if (count == 0)
                {
                    MessageBox.Show("Пока нет отзывов.");
                    return;
                }

                var window = new ServiceReviewsWindow(reviews, avg, count);
                window.ShowDialog();
            }
        }
    }

    public class CategoryGroup
    {
        public string Name { get; set; }
        public List<Service> Services { get; set; }
    }
}

