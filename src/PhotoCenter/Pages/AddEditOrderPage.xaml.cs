using PhotoCenter.Models;
using PhotoCenter.Presenter;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PhotoCenter.Pages
{
    public partial class AddEditOrderPage : Page
    {
        public class UserDisplayItem
        {
            public int User_id { get; set; }
            public string FullName { get; set; }
        }

        public ObservableCollection<UserDisplayItem> AvailableUsers { get; } = new ObservableCollection<UserDisplayItem>();
        public ObservableCollection<Service> AvailableServices { get; } = new ObservableCollection<Service>();
        public ObservableCollection<Status_order> AvailableStatuses { get; } = new ObservableCollection<Status_order>();
        public ObservableCollection<Type_payment> AvailablePaymentTypes { get; } = new ObservableCollection<Type_payment>();

        private readonly Order _order = new Order();
        private int _selectedServiceId = 0;
        private int _selectedPaymentTypeId = 0;
        private readonly OrderPresenter _orderPresenter = new OrderPresenter();
        private readonly bool _isEditMode;

        public AddEditOrderPage()
        {
            InitializeComponent();
            LoadReferenceData();
            _order.Date = DateTime.Today;
            DataContext = _order;
        }

        public AddEditOrderPage(Order existingOrder)
        {
            InitializeComponent();
            _isEditMode = true;
            _order = existingOrder;
            LoadReferenceData();
            DataContext = _order;


            var position = _orderPresenter.GetOrderPositionByOrderId(existingOrder.Order_id);
            if (position != null)
            {
                _selectedServiceId = position.Service_id;
                ServiceComboBox.SelectedItem = AvailableServices.FirstOrDefault(s => s.Service_id == position.Service_id);
            }


            if (existingOrder.Payment_id > 0)
            {
                var payment = new PaymentPresenter().GetPaymentById(existingOrder.Payment_id);
                if (payment != null)
                {
                    _selectedPaymentTypeId = payment.Type_payment_id;
                    PaymentTypeComboBox.SelectedItem = AvailablePaymentTypes.FirstOrDefault(t => t.Type_payment_id == payment.Type_payment_id);
                }
            }

            DatePicker.SelectedDate = existingOrder.Date;
        }

        private void LoadReferenceData()
        {
            var userPresenter = new UserPresenter();
            var servicePresenter = new ServicePresenter();
            var statusPresenter = new StatusOrderPresenter();
            var paymentTypePresenter = new PaymentTypePresenter();

            AvailableUsers.Clear();
            foreach (var user in userPresenter.Users.Where(u => u.Role_id == 1))
            {
                string fullName = $"{user.Surname} {user.Name} {user.Patronymic}".Trim();
                if (string.IsNullOrEmpty(fullName)) fullName = "(без имени)";
                AvailableUsers.Add(new UserDisplayItem { User_id = user.User_id, FullName = fullName });
            }

            AvailableServices.Clear();
            foreach (var svc in servicePresenter.Services)
                AvailableServices.Add(svc);

            AvailableStatuses.Clear();
            foreach (var status in statusPresenter.GetStatuses())
                AvailableStatuses.Add(status);

            AvailablePaymentTypes.Clear();
            foreach (var type in paymentTypePresenter.GetPaymentTypes())
                AvailablePaymentTypes.Add(type);
        }

        private void ServiceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ServiceComboBox.SelectedItem is Service svc)
            {
                _selectedServiceId = svc.Service_id;
                _order.General_sum = svc.Cost;
            }
            else
            {
                _selectedServiceId = 0;
                _order.General_sum = 0;
            }
        }

        private void PaymentTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PaymentTypeComboBox.SelectedItem is Type_payment type)
            {
                _selectedPaymentTypeId = type.Type_payment_id;
            }
            else
            {
                _selectedPaymentTypeId = 0;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (_order.User_id == 0) { MessageBox.Show("Выберите клиента."); return; }
            if (_selectedServiceId == 0) { MessageBox.Show("Выберите услугу."); return; }
            if (_order.Status_order_id == 0) { MessageBox.Show("Выберите статус."); return; }
            if (_selectedPaymentTypeId == 0) { MessageBox.Show("Выберите тип оплаты."); return; }
            if (_order.Date == default) { MessageBox.Show("Укажите дату."); return; }

            try
            {
                if (!_isEditMode)
                    _order.Number = new Random().Next(10000, 99999);

                _orderPresenter.SaveOrder(_order, _selectedServiceId, _selectedPaymentTypeId);
                MessageBox.Show("Заказ сохранён!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}