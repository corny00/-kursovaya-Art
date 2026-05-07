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
    /// Логика взаимодействия для EditProfilePage.xaml
    /// </summary>
    public partial class EditProfilePage : Page
    {
        private readonly User _originalUser;
        private User _editedUser;
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public EditProfilePage(User user)
        {
            InitializeComponent();
            _originalUser = user;
            LoadUserData();
            DataContext = this;
        }

        private void LoadUserData()
        {
            Surname = _originalUser.Surname ?? "";
            FirstName = _originalUser.Name ?? "";
            Patronymic = _originalUser.Patronymic ?? "";
            Email = _originalUser.Authorization_data?.Login ?? "";
            Phone = _originalUser.Phone ?? "";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                MessageBox.Show("Имя обязательно для заполнения.");
                return;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                MessageBox.Show("Email обязателен для заполнения.");
                return;
            }

            try
            {
               
                _editedUser = new User
                {
                    User_id = _originalUser.User_id,
                    Surname = Surname,
                    Name = FirstName,
                    Patronymic = Patronymic,
                    Phone = Phone,
                    Role_id = _originalUser.Role_id,
                    Authorization_data = new Authorization_data
                    {
                        User_id = _originalUser.User_id,
                        Login = Email,
                        Password = _originalUser.Authorization_data?.Password ?? ""
                    }
                };

                var presenter = new UserPresenter();
                presenter.SaveUser(_editedUser);
                AppState.CurrentUser = _editedUser;
                MessageBox.Show("Данные успешно сохранены!");
                NavigationService.Navigate(new ProfilePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
