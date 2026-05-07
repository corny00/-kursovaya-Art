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
    /// Логика взаимодействия для ServiceAdminPage.xaml
    /// </summary>
    public partial class ServiceAdminPage : Page
    {

        private ServicePresenter _servicePresenter;
        private List<Service> _allServices;
        private List<Category_service> _categories;
        private List<Type_service> _types;

        public ServiceAdminPage()
        {
            InitializeComponent();
            LoadServices();
        }

        private void LoadServices()
        {
            _servicePresenter = new ServicePresenter();
            _allServices = _servicePresenter.Services;
            _categories = _servicePresenter.GetCategories();
            _types = _servicePresenter.GetTypeServices();
            SetupFilters();
            ApplyFilters();
        }

        private void SetupFilters()
        {
            var categoriesWithAll = new List<Category_service> { new Category_service { Category_service_id = -1, Name = "Все" } };
            categoriesWithAll.AddRange(_categories);
            FilterCategoryCombo.ItemsSource = categoriesWithAll;
            FilterCategoryCombo.SelectedIndex = 0;

            var typesWithAll = new List<Type_service> { new Type_service { Type_service_id = -1, Name = "Все" } };
            typesWithAll.AddRange(_types);
            FilterTypeCombo.ItemsSource = typesWithAll;
            FilterTypeCombo.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            var filtered = _allServices.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(FilterNameBox.Text))
            {
                string search = FilterNameBox.Text.Trim().ToLower();
                filtered = filtered.Where(s => s.Name.ToLower().Contains(search));
            }

            if (FilterCategoryCombo.SelectedItem is Category_service selectedCat && selectedCat.Category_service_id != -1)
            {
                filtered = filtered.Where(s => s.Category_service_id == selectedCat.Category_service_id);
            }

            if (FilterTypeCombo.SelectedItem is Type_service selectedType && selectedType.Type_service_id != -1)
            {
                filtered = filtered.Where(s => s.Type_service_id == selectedType.Type_service_id);
            }

            ServiceDataGrid.ItemsSource = filtered.ToList();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            FilterNameBox.Clear();
            FilterCategoryCombo.SelectedIndex = 0; 
            FilterTypeCombo.SelectedIndex = 0;     
            ApplyFilters();
        }

        private void FilterNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterCategoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FilterTypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditServicePage());
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServiceDataGrid.SelectedItem as Service;
            if (selected != null)
            {
                NavigationService.Navigate(new AddEditServicePage(selected));
            }
            else
            {
                MessageBox.Show("Выберите услугу для редактирования.");
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = ServiceDataGrid.SelectedItem as Service;
            if (selected != null)
            {
                var result = MessageBox.Show($"Удалить услугу \"{selected.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _servicePresenter.DeleteService(selected.Service_id);
                    LoadServices(); 
                    MessageBox.Show("Услуга удалена.");
                }
            }
            else
            {
                MessageBox.Show("Выберите услугу для удаления.");
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadServices();
        }
    }
}
