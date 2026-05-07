using System;
using System.Collections;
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
    /// Логика взаимодействия для ReviewWindow.xaml
    /// </summary>
    public partial class ReviewWindow : Window
    {
        public int SelectedRating { get; private set; }
        public string Comment { get; private set; }

        public ReviewWindow(string serviceName)
        {
            InitializeComponent();
            ServiceNameText.Text = serviceName;
        }

        private void Star_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string tag && int.TryParse(tag, out int rating))
            {
                SelectedRating = rating;
                UpdateStarColors();
            }
        }

        private void UpdateStarColors()
        {
            var stars = new[] { Star1, Star2, Star3, Star4, Star5 };
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].Foreground = i < SelectedRating ? Brushes.Gold : Brushes.Gray;
            }
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedRating == 0)
            {
                MessageBox.Show("Пожалуйста, выберите оценку.");
                return;
            }

            Comment = CommentBox.Text;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
