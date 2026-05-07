using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Models
{
    internal class Image
    {
        public int Image_id { get; set; }
        public string Name { get; set; }
        public byte[] Data_image { get; set; }
        public DateTime Upload_date { get; set; }
        public DateTime Update_date { get; set; }
        public bool IsViewed { get; set; }
        public int User_id { get; set; }
        public int Status_image_id { get; set; }
        public int Type_image_id { get; set; }

        public User User { get; set; }
        public Status_image Status_image { get; set; }
        public Type_image Type_image { get; set; }
    }
}
