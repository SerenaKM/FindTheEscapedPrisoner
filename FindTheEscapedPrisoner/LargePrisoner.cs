using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindTheEscapedPrisoner
{
    public class LargePrisoner : Prisoner
    {
        //#######################
        // Instance variable

        // Variable to count how many times Large Prisoner has been captured. Large prisoner must be found twice before going back to jail.
        private int _captureCount;

        //#######################
        // Constructor
        public LargePrisoner(bool visible)
            : base(visible) 
        {
        }

        //#######################
        // Methods

        /// <summary>
        /// Method to increment capture count
        /// </summary>
        public void CountCapture()
        {
            _captureCount++;
        }

        /// <summary>
        /// Method to return how many times Large Prisoner has been caught
        /// </summary>
        public int GetCaptureCount()
        { 
            return _captureCount; 
        }

        /// <summary>
        /// Draw large prisoner method returns a bitmap of large prisoner image
        /// </summary>
        public Bitmap DrawLargePrisoner()
        {
            // Create a blank image with specified width and height
            int width = 100;
            int height = 100;
            Bitmap largePrisoner = new Bitmap(width, height);

            // Create a graphics object from Bitmap
            using Graphics graphics = Graphics.FromImage(largePrisoner);
            {
                // Convert byte to image
                byte[] image = Resource1.Large_Prisoner;
                using (MemoryStream ms = new MemoryStream(image))
                {
                    Image img = Image.FromStream(ms);

                    // Draw on Graphics object
                    graphics.DrawImage(img, new Rectangle(0, 0, width, height));
                }
            }

            return largePrisoner;
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion
            // Reference: https://www.c-sharpcorner.com/blogs/how-to-generate-image-using-c-sharp2
        }
    }
}
