using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindTheEscapedPrisoner
{
    public class SmallPrisoner : Prisoner
    {
        //#######################
        // Constructor
        public SmallPrisoner (bool visible)
            : base (visible) 
        {
        }

        //########################
        // Method

        /// <summary>
        /// Draw small prisoner method returns a bitmap of small prisoner image
        /// </summary>
        public Bitmap DrawSmallPrisoner()
        {
            // Create a blank image with specified width and height
            int width = 75;
            int height = 75;
            Bitmap smallPrisoner = new Bitmap(width, height);

            // Create a graphics object from Bitmap
            using Graphics graphics = Graphics.FromImage(smallPrisoner);
            {
                // Convert byte to image
                byte[] image = Resource1.Small_Prisoner;
                using (MemoryStream ms = new MemoryStream(image))
                {
                    Image img = Image.FromStream(ms);

                    // Draw on Graphics object
                    graphics.DrawImage(img, new Rectangle(0, 0, width, height));
                }
            }

            return smallPrisoner;
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion
            // Reference: https://www.c-sharpcorner.com/blogs/how-to-generate-image-using-c-sharp2
        }
    }
}
