using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindTheEscapedPrisoner
{
    public class Policeman
    {
        //##########################
        // Instance variable
        private string _name;

        //##########################
        // Constructor
        public Policeman (string name)
        {
            _name = name;
        }

        //#########################
        // Properties

        /// <summary>
        /// Name of policeman
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        //##########################
        // Methods

        /// <summary>
        /// Draw policeman method returns a bitmap of policeman image
        /// </summary>
        public Bitmap DrawPoliceman()
        {
            // Create a blank image with specified width and height
            int width = 100;
            int height = 100;
            Bitmap policeman = new Bitmap(width, height);

            // Create a graphics object from Bitmap
            using Graphics graphics = Graphics.FromImage(policeman);
            {
                // Convert byte to image
                byte[] image = Resource1.Policeman;
                using (MemoryStream ms = new MemoryStream(image))
                {
                    Image img = Image.FromStream(ms);

                    // Draw on Graphics object
                    graphics.DrawImage(img, new Rectangle(0,0,width, height));
                }
            }

            return policeman;
            // Reference: https://stackoverflow.com/questions/9173904/byte-array-to-image-conversion
            // Reference: https://www.c-sharpcorner.com/blogs/how-to-generate-image-using-c-sharp2
        }

    }
}
