using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ava.model
{
    public class Order
    {

        public int Id { get; set; }

        public string Order_Code { get; set; }

        public string Status { get; set; }

        public IBrush Color {
            get {
                if (Status == "В прокате")
                {
                    return Brushes.GreenYellow;
                }
                else {

                    return Brushes.Blue;
                        }
             
            }
        
        }

        public Bitmap Image
        {
            get
            {
                return new Bitmap(
                    AssetLoader.Open(
                        new Uri("avares://ava/Images/Hello.jpg")
                    )
                );
            }
        }
    }
}
