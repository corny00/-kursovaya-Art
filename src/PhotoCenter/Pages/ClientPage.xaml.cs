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
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        private readonly UserPresenter _userPresenter = new UserPresenter();
        private List<ClientSummaryPresenter> _allClients;


        public ClientPage()
        {
            InitializeComponent();
            LoadClient();
        }

        private void LoadClient()
        {
            _allClients = _userPresenter.GetClientSummaryList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allClients.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(FilterFullNameBox.Text))
            {
                string search = FilterFullNameBox.Text.Trim().ToLower();
                filtered = filtered.Where(c => c.FullName.ToLower().Contains(search));
            }
            if (!string.IsNullOrWhiteSpace(FilterPhoneBox.Text))
            {
                string phone = FilterPhoneBox.Text.Trim();
                filtered = filtered.Where(c => c.Phone.Contains(phone));
            }

            ClientDataGrid.ItemsSource = filtered.ToList();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            FilterFullNameBox.Clear();
            FilterPhoneBox.Clear();
            ApplyFilters();
        }

        private void FilterFullNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterPhoneBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditClientPage());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientDataGrid.SelectedItem is ClientSummaryPresenter selectedSummary)
            {
                var fullUser = new UserPresenter().Users.FirstOrDefault(u => u.User_id == selectedSummary.User_id);

                if (fullUser != null)
                {
                    NavigationService.Navigate(new AddEditClientPage(fullUser));
                }
                else
                {
                    MessageBox.Show("Пользователь не найден.");
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ClientDataGrid.SelectedItem is ClientSummaryPresenter selectedSummary)
            {
                var result = MessageBox.Show( "Вы уверены, что хотите удалить этого клиента?", "Подтверждение удаления", MessageBoxButton.YesNo,  MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _userPresenter.DeleteUser(selectedSummary.User_id);
                        LoadClient(); 
                        MessageBox.Show("Клиент успешно удалён.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                    }
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClient();
        }
    }
}
