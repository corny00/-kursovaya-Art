using Microsoft.Win32;
using PhotoCenter.Models;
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
    /// Логика взаимодействия для OrderSuccessPage.xaml
    /// </summary>
    public partial class OrderSuccessPage : Page
    {
        private readonly Order _order;
        private readonly Service _service;

        public OrderSuccessPage(Order order, Service service)
        {
            InitializeComponent();
            _order = order;
            _service = service;
        }

        private void DownloadReceipt_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               
                string receiptContent = $@"
ФОТОЦЕНТР «РАССВЕТ»
ИНН 1234567890

Услуга: {_service.Name}
Статус: Готово
Сумма: {_order.General_sum:F0} ₽
Заказ №{_order.Number}
Дата: {_order.Date:dd.MM.yyyy HH:mm}

";

                var saveFileDialog = new SaveFileDialog
                {
                    FileName = $"Чек_заказ_{_order.Number}.doc",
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
                MessageBox.Show($"Ошибка при создании чека:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MyOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ServicePage());
        }
    }
}
