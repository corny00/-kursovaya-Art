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
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        private readonly OrderPresenter _orderPresenter = new OrderPresenter();
        private List<OrderDisplayPresenter> _allOrders;
        private List<Status_order> _statuses;

        public OrderPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            _allOrders = _orderPresenter.GetOrderDisplayList();
            _statuses = _orderPresenter.GetOrderStatuses(); // ← новый метод

            SetupFilters();
            ApplyFilters();
        }

        private void SetupFilters()
        {
            var statusesWithAll = new List<Status_order> { new Status_order() { Status_order_id = -1, Name = "Все" } };
            statusesWithAll.AddRange(_statuses);
            FilterStatusCombo.ItemsSource = statusesWithAll;
            FilterStatusCombo.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            var filtered = _allOrders.AsEnumerable();


            if (!string.IsNullOrWhiteSpace(FilterClientBox.Text))
            {
                string search = FilterClientBox.Text.Trim().ToLower();
                filtered = filtered.Where(o => o.Client_name.ToLower().Contains(search));
            }


            if (FilterStatusCombo.SelectedItem is Status_order selectedStatus && selectedStatus.Status_order_id != -1)
            {
                filtered = filtered.Where(o => o.Status_name == selectedStatus.Name);
            }

            OrdersDataGrid.ItemsSource = filtered.ToList();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            FilterClientBox.Clear();
            FilterStatusCombo.SelectedIndex = 0;
            ApplyFilters();
        }

        private void FilterClientBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterStatusCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is OrderDisplayPresenter selected)
            {

                var fullOrder = _orderPresenter.GetFullOrderById(selected.Order_id);
                if (fullOrder != null)
                {
                    NavigationService.Navigate(new AddEditOrderPage(fullOrder));
                }
                else
                {
                    MessageBox.Show("Заказ не найден.");
                }
            }
        }
        

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is OrderDisplayPresenter selectedOrder)
            {
                var result = MessageBox.Show( $"Вы уверены, что хотите удалить заказ №{selectedOrder.Number}?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _orderPresenter.DeleteOrder(selectedOrder.Order_id); 
                        LoadOrders();
                        MessageBox.Show("Заказ успешно удалён.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }
    }
}
