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
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private readonly UserPresenter _userPresenter;
        private readonly User _newUser;

        public RegisterPage()
        {
            InitializeComponent();
            _userPresenter = new UserPresenter();

          
            _newUser = new User
            {
                Authorization_data = new Authorization_data()
            };

            DataContext = _newUser; 
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            _newUser.Authorization_data.Password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(_newUser.Name) || string.IsNullOrWhiteSpace(_newUser.Surname) ||
                string.IsNullOrWhiteSpace(_newUser.Authorization_data.Login) ||string.IsNullOrWhiteSpace(_newUser.Authorization_data.Password))
            {
                MessageBox.Show("Все поля обязательны для заполнения.");
                return;
            }

            if (_newUser.Authorization_data.Password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать не менее 6 символов.");
                return;
            }

            var existing = _userPresenter.Users.Find(u => u.Authorization_data?.Login == _newUser.Authorization_data.Login);
            if (existing != null)
            {
                MessageBox.Show("Пользователь с таким email уже существует.");
                return;
            }

            _newUser.Role_id = 1; 

            try
            {
                _userPresenter.SaveUser(_newUser);
                MessageBox.Show("Регистрация прошла успешно!");
                MenuPage.Instance?.ShowUserMenu();
                NavigationService.Navigate(new ServicePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
