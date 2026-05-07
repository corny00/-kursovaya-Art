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
    /// Логика взаимодействия для BookingSelectionPage.xaml
    /// </summary>
    public partial class BookingSelectionPage : Page
    {
        private Service _selectedService;
        private DateTime _currentDate;
        private TimeSlot _selectedSlot;

        public BookingSelectionPage(Service service)
        {
            InitializeComponent();
            _selectedService = service;
            ServiceNameText.Text = _selectedService.Name;
            ServiceCostText.Text = $"{_selectedService.Cost} ₽";

            _currentDate = DateTime.Today.AddDays(1);
            LoadTimeSlots();
        }

        private void LoadTimeSlots()
        {
            TimeSlotsPanel.Children.Clear();
            var now = DateTime.Now;
            var bookingPresenter = new BookingPresenter();


            SelectedDateText.Text = _currentDate.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("ru-RU"));

            for (int hour = 9; hour < 19; hour++) 
            {
                for (int min = 0; min < 60; min += 30)
                {
                    var start = new DateTime(_currentDate.Year, _currentDate.Month, _currentDate.Day, hour, min, 0);
                    var end = start.AddMinutes(30);

                
                    bool isPast = false;
                    if (_currentDate.Date == DateTime.Today)
                    {
                        isPast = start <= now; 
                    }
                    else
                    {
                        isPast = start < now; 
                    }

                    bool isOccupied = bookingPresenter.IsSlotOccupied(start, end);
                    bool isEnabled = !isPast && !isOccupied;

                    var button = new Button
                    {
                        Content = start.ToString("HH:mm"),
                        Width = 90,
                        Height = 40,
                        Margin = new Thickness(6),
                        IsEnabled = isEnabled,
                        Tag = new TimeSlot { Start = start, End = end, IsEnabled = isEnabled }
                    };
                    button.Background = new SolidColorBrush(Color.FromRgb(247, 250, 252));
                    button.BorderBrush = new SolidColorBrush(Color.FromRgb(226, 232, 240));
                    button.Foreground = Brushes.Black;
                    button.FontSize = 13;

                    button.Click += (s, e) =>
                    {
 
                        foreach (Button btn in TimeSlotsPanel.Children)
                        {
                            btn.Background = new SolidColorBrush(Color.FromRgb(247, 250, 252));
                            btn.Foreground = Brushes.Black;
                        }


                        var clickedBtn = (Button)s;
                        clickedBtn.Background = new SolidColorBrush(Color.FromRgb(49, 130, 206));
                        clickedBtn.Foreground = Brushes.White;
                        _selectedSlot = clickedBtn.Tag as TimeSlot;
                    };

                    TimeSlotsPanel.Children.Add(button);
                }
            }
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DatePicker dp && dp.SelectedDate.HasValue)
            {
                _currentDate = dp.SelectedDate.Value;
                _selectedSlot = null;
                LoadTimeSlots();
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private async void NextButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSlot == null)
            {
                MessageBox.Show("Выберите доступное время.");
                return;
            }

            var nextButton = (Button)sender;
            nextButton.IsEnabled = false;
            nextButton.Content = "Создание...";

            try
            {
                var bookingPresenter = new BookingPresenter();
                var bookingId = bookingPresenter.CreateBooking(
                    userId: AppState.CurrentUser.User_id,
                    startDate: _selectedSlot.Start,
                    endDate: _selectedSlot.End,
                    statusId: 1
                );

                if (bookingId > 0)
                {
                    NavigationService.Navigate(new OrderCheckoutPage(_selectedService, bookingId));
                }
                else
                {
                    MessageBox.Show("Не удалось создать бронирование.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                if (nextButton.Parent != null)
                {
                    nextButton.IsEnabled = true;
                    nextButton.Content = "Далее";
                }
            }
        }
    }
}
