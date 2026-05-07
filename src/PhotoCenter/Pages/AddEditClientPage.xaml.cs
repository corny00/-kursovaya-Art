using PhotoCenter.Models;
using PhotoCenter.Presenter;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для AddEditClientPage.xaml
    /// </summary>
    public partial class AddEditClientPage : Page
    {

        private readonly User _user = new User(); 
        private readonly UserPresenter _userPresenter = new UserPresenter();

      
        public AddEditClientPage()
        {
            InitializeComponent();
            _user.Authorization_data = new Authorization_data();
            DataContext = _user;
        }

        public AddEditClientPage(User existingUser)
        {
            InitializeComponent();

            _user = existingUser;
            if (_user.Authorization_data == null)
                _user.Authorization_data = new Authorization_data();

            PasswordBox.Password = _user.Authorization_data.Password ?? "";
            DataContext = _user;
        }

   

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_user.Surname))
            {
                MessageBox.Show("Введите фамилию.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_user.Name))
            {
                MessageBox.Show("Введите имя.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_user.Phone))
            {
                MessageBox.Show("Введите телефон.");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите пароль.");
                return;
            }

            _user.Role_id = 1;

            if (_user.Role_id == 0)
            {
                MessageBox.Show("Выберите роль.");
                return;
            }

            _user.Authorization_data.Login = (_user.Authorization_data.Login ?? "").Trim();
            _user.Authorization_data.Password = PasswordBox.Password.Trim();
            _user.Authorization_data.User_id = _user.User_id; 

            try
            {
                _userPresenter.SaveUser(_user);
                MessageBox.Show("Пользователь успешно сохранён!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
