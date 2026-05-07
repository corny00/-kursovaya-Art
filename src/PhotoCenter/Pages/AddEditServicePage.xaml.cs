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
    /// Логика взаимодействия для AddEditServicePage.xaml
    /// </summary>
    public partial class AddEditServicePage : Page
    {
        public ObservableCollection<Category_service> AvailableCategories { get; } = new ObservableCollection<Category_service>();
        public ObservableCollection<Type_service> AvailableTypes { get; } = new ObservableCollection<Type_service>();

        private readonly Service _service = new Service();
        private readonly ServicePresenter _servicePresenter = new ServicePresenter();
        private readonly bool _isEditMode;

        public AddEditServicePage()
        {
            InitializeComponent();
            LoadReferenceData();
            DataContext = _service; 
        }

        public AddEditServicePage(Service existingService)
        {
            InitializeComponent();
            _service = existingService; 
            LoadReferenceData();
            DataContext = _service;
        }

        private void LoadReferenceData()
        {
            var categoryPresenter = new CategoryPresenter();
            var typePresenter = new TypePresenter();

            AvailableCategories.Clear();
            foreach (var cat in categoryPresenter.GetCategories())
                AvailableCategories.Add(cat);

            AvailableTypes.Clear();
            foreach (var type in typePresenter.GetTypes())
                AvailableTypes.Add(type);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_service.Name))
            {
                MessageBox.Show("Введите название услуги.");
                return;
            }

            if (_service.Category_service_id == 0)
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }

            if (_service.Type_service_id == 0)
            {
                MessageBox.Show("Выберите тип.");
                return;
            }

            try
            {
                _servicePresenter.SaveService(_service);
                MessageBox.Show("Услуга успешно сохранена!");
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }
    }
}
