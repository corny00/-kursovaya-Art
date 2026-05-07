using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace PhotoCenter.Presenter
{
 
        public class PhotoProcessingViewModel
        {
            public ObservableCollection<PhotoPreviewItem> PreviewPhotos { get; } = new ObservableCollection<PhotoPreviewItem>();

            public int SelectedOrderId { get; set; }

            public int AddedFilesCount => PreviewPhotos.Count;
            public bool CanUpload => PreviewPhotos.Count > 0 && SelectedOrderId > 0;
        }

        public class PhotoPreviewItem
        {
            public int Index { get; set; }
            public string FileName { get; set; }
            public string ShortFileName { get; set; }
            public byte[] FileData { get; set; }
            public BitmapImage Thumbnail { get; set; }
        }
    }

