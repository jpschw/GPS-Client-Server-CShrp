using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPSServer
{
    class Utilities
    {
        public static Image Base64StringToBitmap(string source)
        {
            byte[] encodedDataAsBytes = System.Convert.FromBase64String(source);
            MemoryStream stream = new MemoryStream(encodedDataAsBytes.Length);
            stream.Write(encodedDataAsBytes, 0, encodedDataAsBytes.Length);
            Image img = Image.FromStream(stream);

            return img;
        }
    }
}
