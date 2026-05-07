using PhotoCenter.Models;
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
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private User _currentUser;

        public string FullName => $"{_currentUser?.Surname} {_currentUser?.Name} {_currentUser?.Patronymic}".Trim();
        public string Email => _currentUser?.Authorization_data?.Login ?? "";
        public string Phone => _currentUser?.Phone ?? "";

        public ProfilePage()
        {
            InitializeComponent();
        }

        private void LoadUserProfile()
        {
            var userPresenter = new UserPresenter();
            _currentUser = userPresenter.GetUserById(AppState.CurrentUser.User_id);

            if (_currentUser == null)
            {
                MessageBox.Show("Не удалось загрузить профиль.");
                NavigationService?.GoBack();
                return;
            }

            DataContext = this;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EditProfilePage(_currentUser));
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserProfile(); 

            var presenter = new PhotoPresenter();
            int unviewedCount = presenter.GetUnviewedPhotosCount(AppState.CurrentUser.User_id);
            NewPhotosNotification.Visibility = unviewedCount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void MyPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MyPhotosPage());
        }
    }
}
