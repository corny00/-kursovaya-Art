using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PhotoCenter.Presenter
{
    public class PhotoViewModel
    {
        public int ImageId { get; set; }
        public byte[] ImageData { get; set; }
        public string ServiceName { get; set; }
        public string StatusName { get; set; }
        public DateTime UploadDate { get; set; }
        public bool IsViewed { get; set; }

        public string UploadDateFormatted => UploadDate.ToString("dd.MM.yyyy HH:mm");

        public bool IsReady => StatusName == "Готово";

        public Brush StatusColor =>
            IsReady ? Brushes.Green : Brushes.Orange;

        public BitmapImage Thumbnail
        {
            get
            {
                if (ImageData == null || ImageData.Length == 0) return null;
                try
                {
                    using (var ms = new MemoryStream(ImageData))
                    {
                        var img = new BitmapImage();
                        img.BeginInit();
                        img.StreamSource = ms;
                        img.DecodePixelWidth = 100;
                        img.CacheOption = BitmapCacheOption.OnLoad;
                        img.EndInit();
                        img.Freeze();
                        return img;
                    }
                }
                catch { return null; }
            }
        }
    }
}

