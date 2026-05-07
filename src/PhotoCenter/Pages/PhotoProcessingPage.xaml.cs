using Microsoft.Win32;
using PhotoCenter.Presenter;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для PhotoProcessingPage.xaml
    /// </summary>
    public partial class PhotoProcessingPage : Page
    {
        private readonly PhotoPresenter _presenter = new PhotoPresenter();
        private readonly ObservableCollection<PhotoPreviewItem> _previewPhotos = new ObservableCollection<PhotoPreviewItem>();

        public PhotoProcessingPage()
        {
            InitializeComponent();
            PreviewList.ItemsSource = _previewPhotos; 
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = _presenter.GetClients();
            ClientCombo.ItemsSource = clients;
        }

        private void ClientCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientCombo.SelectedValue is int clientId)
            {
                var orders = _presenter.GetProcessingOrdersByClientId(clientId);
                OrderCombo.ItemsSource = orders;
            }
            else
            {
                OrderCombo.ItemsSource = null;
            }
            UpdateUI();
        }

        private void OrderCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateUI();
        }

        private void SelectFilesButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                foreach (var filePath in dialog.FileNames)
                {
                    try
                    {
                        var fileName = System.IO.Path.GetFileName(filePath);
                        var shortName = fileName.Length > 12 ? fileName.Substring(0, 9) + "..." : fileName;
                        var data = File.ReadAllBytes(filePath);

                        using (var ms = new MemoryStream(data))
                        {
                            var bmp = new BitmapImage();
                            bmp.BeginInit();
                            bmp.StreamSource = ms;
                            bmp.DecodePixelWidth = 100;
                            bmp.CacheOption = BitmapCacheOption.OnLoad;
                            bmp.EndInit();
                            bmp.Freeze();

                            _previewPhotos.Add(new PhotoPreviewItem
                            {
                                FileName = fileName,
                                ShortFileName = shortName,
                                FileData = data,
                                Thumbnail = bmp
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла {System.IO.Path.GetFileName(filePath)}:\n{ex.Message}");
                    }
                }
                UpdateUI();
            }
        }

        private void RemovePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is PhotoPreviewItem item)
            {
                _previewPhotos.Remove(item);
                UpdateUI();
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _previewPhotos.Clear();
            ClientCombo.SelectedIndex = -1;
            OrderCombo.SelectedIndex = -1;
            UpdateUI();
        }

        private void UploadAndFinishButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(OrderCombo.SelectedValue is int orderId) || orderId <= 0)
            {
                MessageBox.Show("Выберите заказ.");
                return;
            }

            if (_previewPhotos.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одну фотографию.");
                return;
            }

            var result = MessageBox.Show( $"Загрузить {_previewPhotos.Count} фото для заказа №{orderId}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var photoFiles = _previewPhotos.Select(p => new PhotoFile
                    {
                        FileName = p.FileName,
                        Data = p.FileData
                    }).ToList();

                    _presenter.SavePhotosToOrder(orderId, photoFiles, AppState.CurrentUser.User_id);

                    MessageBox.Show("Фотографии успешно загружены!");
                    ResetButton_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
                }
            }
        }

        private void UpdateUI()
        {
            FilesCountText.Text = $"({_previewPhotos.Count} выбрано)";
            bool canUpload = _previewPhotos.Count > 0 && OrderCombo.SelectedValue is int id && id > 0;
            UploadButton.IsEnabled = canUpload;
        }
    }

    public class PhotoPreviewItem
    {
        public string FileName { get; set; }
        public string ShortFileName { get; set; }
        public byte[] FileData { get; set; }
        public BitmapImage Thumbnail { get; set; }
    }
}

