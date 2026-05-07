using Microsoft.Win32;
using PhotoCenter.Presenter;
using PhotoCenter.Windows;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ServicePage.xaml
    /// </summary>
    public partial class ServicePage : Page
    {
        public ServicePage()
        {
            InitializeComponent();
            var presenter = new OrderPresenter();
            var orders = presenter.GetOrdersForUser(AppState.CurrentUser.User_id);
            DataContext = new { ServiceCards = orders };
        }
        private void ActionButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is OrderDisplayPresenter order)
            {
                switch (order.Status_name)
                {
                    case "Готово":
                        DownloadReceipt(order);
                        break;

                    case "Ожидает оплаты":
                        if (order.Booking_id.HasValue && order.Booking_id > 0)
                        {
                            var orderPresenter = new OrderPresenter();
                            var orderPosition = orderPresenter.GetOrderPositionByOrderId(order.Order_id);
                            if (orderPosition != null)
                            {
                                var servicePresenter = new ServicePresenter();
                                var service = servicePresenter.Services
                                    .FirstOrDefault(s => s.Service_id == orderPosition.Service_id);

                                if (service != null)
                                {
                                    NavigationService.Navigate(new OrderCheckoutPage(service, order.Booking_id.Value));
                                }
                                else
                                {
                                    MessageBox.Show("Не удалось найти услугу.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Бронирование не найдено. Обратитесь в поддержку.");
                        }
                        break;

                    case "В работе":
                        ShowOrderDetails(order);
                        break;

                    default:
                        MessageBox.Show($"Действие недоступно для статуса: {order.Status_name}");
                        break;
                }
            }
        }

        private void DownloadReceipt(OrderDisplayPresenter order)
        {
            try
            {
                string receiptContent = $@"
ФОТОЦЕНТР «РАССВЕТ»
ИНН 1234567890

Услуга: {order.Service_name}
Статус: {order.Status_name}
Сумма: {order.General_sum:F0} ₽
Заказ №{order.Number}
Дата: {order.Date:dd.MM.yyyy HH:mm}
";

                var saveFileDialog = new SaveFileDialog
                {
                    FileName = $"Чек_заказ_{order.Number}.doc",
                    DefaultExt = ".doc",
                    Filter = "Документ Word (.doc)|*.doc|Все файлы|*.*"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;
                    File.WriteAllText(filePath, receiptContent, Encoding.UTF8);
                    MessageBox.Show($"Чек успешно сохранён:\n{filePath}", "Готово",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

           
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании чека:\n{ex.Message}");
            }
        }

        private void ShowOrderDetails(OrderDisplayPresenter order)
        {
            string details = $@"
Заказ №{order.Number}
Статус: {order.Status_name}
Услуга: {order.Service_name}
Сумма: {order.General_sum:F0} ₽
Дата: {order.Date:dd.MM.yyyy HH:mm}
";
            MessageBox.Show(details, "Информация о заказе");
        }

        private void ReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is OrderDisplayPresenter order)
            {
                var reviewWindow = new ReviewWindow(order.Service_name);
                if (reviewWindow.ShowDialog() == true)
                {
                    var orderPresenter = new OrderPresenter();
                    var orderPosition = orderPresenter.GetOrderPositionByOrderId(order.Order_id);
                    if (orderPosition == null)
                    {
                        MessageBox.Show("Не удалось найти данные заказа.");
                        return;
                    }
                    var reviewPresenter = new ReviewPresenter();
                    reviewPresenter.AddReview(
                        order.Order_id,
                        orderPosition.Service_id,
                        AppState.CurrentUser.User_id,
                        reviewWindow.SelectedRating,
                        reviewWindow.Comment
                    );

                    MessageBox.Show("Спасибо за ваш отзыв!");

                    var orders = orderPresenter.GetOrdersForUser(AppState.CurrentUser.User_id);
                    DataContext = new { ServiceCards = orders };
                }
            }
        }
    }
}
