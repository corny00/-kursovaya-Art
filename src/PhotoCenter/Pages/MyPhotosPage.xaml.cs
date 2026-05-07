using Microsoft.Win32;
using PhotoCenter.Presenter;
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
    /// Логика взаимодействия для MyPhotosPage.xaml
    /// </summary>
    public partial class MyPhotosPage : Page
    {
        private List<PhotoViewModel> _photos;
        private PhotoViewModel _selectedPhoto;

        public MyPhotosPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserPhotos();
        }

        private void LoadUserPhotos()
        {
            var presenter = new PhotoPresenter();
            _photos = presenter.GetPhotosByUserId(AppState.CurrentUser.User_id);

            if (_photos == null || !_photos.Any())
            {
                NoPhotosMessage.Visibility = Visibility.Visible;
                return;
            }

            NoPhotosMessage.Visibility = Visibility.Collapsed;
            DataContext = _photos; 

            presenter.MarkPhotosAsViewed(AppState.CurrentUser.User_id);
        }

        private void DownloadButton_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.Tag is int imageId)
            {
                var photo = _photos.FirstOrDefault(p => p.ImageId == imageId);
                if (photo?.ImageData != null && photo.ImageData.Length > 0)
                {
                    var dialog = new SaveFileDialog
                    {
                        FileName = $"photo_{imageId}.jpg",
                        Filter = "JPEG|*.jpg|PNG|*.png|Все файлы|*.*"
                    };
                    if (dialog.ShowDialog() == true)
                    {
                        File.WriteAllBytes(dialog.FileName, photo.ImageData);
                        MessageBox.Show("Фотография сохранена!");
                    }
                }
            }
        }
       
    }



    public abstract class PhotoListItem { }

    public class GroupHeaderItem : PhotoListItem
    {
        public string ServiceName { get; set; }
    }

    public class PhotoItem : PhotoListItem
    {
        public PhotoViewModel Photo { get; set; }
    }

    public class PhotoItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate GroupHeaderTemplate { get; set; }
        public DataTemplate PhotoTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is GroupHeaderItem)
                return GroupHeaderTemplate;
            else if (item is PhotoItem)
                return PhotoTemplate;
            else
                return base.SelectTemplate(item, container);
        }
    }
}
