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
    /// Логика взаимодействия для OrderCheckoutPage.xaml
    /// </summary>
    public partial class OrderCheckoutPage : Page
    {
        private readonly Service _selectedService;
        private readonly int _bookingId; 

       
        public OrderCheckoutPage(Service selectedService, int bookingId)
        {
            InitializeComponent();
            _selectedService = selectedService;
            _bookingId = bookingId; 

            TotalAmountText.Text = $"{_selectedService.Cost} ₽";
            PaymentTypeComboBox.SelectedIndex = 0; 
        }

        private void PaymentTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PaymentTypeComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                CardDetailsPanel.Visibility = selectedItem.Content.ToString() == "Карта" ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var paymentType = (PaymentTypeComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (paymentType == null)
            {
                MessageBox.Show("Выберите тип оплаты.");
                return;
            }

            int paymentTypeId = paymentType == "Наличные" ? 1 : 2;

            if (paymentType == "Карта")
            {
                if (string.IsNullOrWhiteSpace(CardNumberTextBox.Text))
                {
                    MessageBox.Show("Введите номер карты.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ExpiryDateTextBox.Text) || !IsValidExpiryDate(ExpiryDateTextBox.Text))
                {
                    MessageBox.Show("Введите корректный срок действия (ММ/ГГ).");
                    return;
                }
            }

            try
            {
                var order = new Order
                {
                    User_id = AppState.CurrentUser.User_id,
                    Status_order_id = 2, 
                    Date = DateTime.Now,
                    Number = GenerateOrderNumber(),
                    General_sum = _selectedService.Cost,
                    Booking_id = _bookingId 
                };

                var presenter = new OrderPresenter();
                presenter.SaveOrder(order, _selectedService.Service_id, paymentTypeId);

                NavigationService.Navigate(new OrderSuccessPage(order, _selectedService));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int GenerateOrderNumber()
        {
            return new Random().Next(10000, 99999); 
        }

        private bool IsValidExpiryDate(string input)
        {
            if (string.IsNullOrWhiteSpace(input) || input.Length != 5 || input[2] != '/')
                return false;

            string[] parts = input.Split('/');
            if (!int.TryParse(parts[0], out int month) || !int.TryParse(parts[1], out int year))
                return false;

            return month >= 1 && month <= 12 && year >= 0 && year <= 99;
        }
    }
}
