using PhotoCenter.Models;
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
using System.Windows.Shapes;

namespace PhotoCenter.Windows
{
    /// <summary>
    /// Логика взаимодействия для ServiceReviewsWindow.xaml
    /// </summary>
    public partial class ServiceReviewsWindow : Window
    {
        public ServiceReviewsWindow(List<Review> reviews, double averageRating, int reviewCount)
        {
            InitializeComponent();
            Header.Text = $"Отзывы ({averageRating:F1} ⭐ из {reviewCount})";
            ReviewsList.ItemsSource = reviews;
        }
    }
}
