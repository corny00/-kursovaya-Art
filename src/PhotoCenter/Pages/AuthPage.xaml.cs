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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void SignButton_Click(object sender, RoutedEventArgs e)
        {
            UserPresenter _userPresenter = new UserPresenter();
            string login = LoginTextBox.Text.Trim();
            string password = PaswordTextBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            User user = _userPresenter.Authorize(login, password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

          
            AppState.CurrentUser = user;
          
            if (user.Role_id == 2)
            {
                MenuPage.Instance?.ShowAdminMenu();
                NavigationService.Navigate(new OrderPage());
            }
            else
            {
                MenuPage.Instance?.ShowUserMenu();
                NavigationService.Navigate(new ServicePage()); 
            }
        }
    }
}

