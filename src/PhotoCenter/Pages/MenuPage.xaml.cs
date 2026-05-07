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
    /// Логика взаимодействия для MenuPage.xaml
    /// </summary>
    public partial class MenuPage : Page
    {
        public static MenuPage Instance { get; private set; }
        public MenuPage()
        {
            InitializeComponent();
            Instance = this;
        }

        public void ShowUserMenu()
        {
            GuestGroup.Visibility = Visibility.Collapsed;
            AuthGroup.Visibility = Visibility.Visible;
            AdmibGroup.Visibility = Visibility.Collapsed;
        }

        public void ShowAdminMenu()
        {
            GuestGroup.Visibility = Visibility.Collapsed;
            AuthGroup.Visibility = Visibility.Collapsed;
            AdmibGroup.Visibility = Visibility.Visible;
        }

        public void ShowGuestMenu()
        {
            GuestGroup.Visibility = Visibility.Visible;
            AuthGroup.Visibility = Visibility.Collapsed;
            AdmibGroup.Visibility = Visibility.Collapsed;
        }

        private void AboutUsButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new AboutUsPage());
        }

        private void ContactsButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ContactsPage());
        }

        private void ServicesButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ServicePage());
        }

        private void MainPageButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new MainPage());
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ProfilePage());
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ServicePage());
        }

        private void OrderServiceButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new AllServicePage());
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AppState.CurrentUser = null;
            ShowGuestMenu();
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new AuthPage());

        }

        private void OrderAdminButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new OrderPage());
        }

        private void ClientButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ClientPage());
        }

        private void ServiceAdminButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new ServiceAdminPage());
        }

        private void StatisticButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new StatisticPage());
        }

        private void ProcessingPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new PhotoProcessingPage());
        }

        private void RatingAnalyticsButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = (MainWindow)Window.GetWindow(this);
            mainWindow.MainFrame.NavigationService.Navigate(new RatingAnalyticsPage());
        }
    }
}
