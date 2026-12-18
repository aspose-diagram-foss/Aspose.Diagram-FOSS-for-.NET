using System.IO;

namespace Aspose.Diagram.Images
{
    /// <summary>
    /// Class is used to read data from TIFF image file directory (IFD).
    /// It helps to read TIFF resolution and check TIFF conformance.
    /// </summary>
    internal class TiffDataReader
    {

        /// <summary>
        /// Returns true if this image is a Tiff
        /// </summary>
        public static bool IsTiff(byte[] data)
        {
            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                // The byte order used within the file. We can use it to detect if this is TIFF or not.
                int byteOrder = reader.ReadInt16();
                return ((byteOrder == 0x4949) || (byteOrder == 0x4d4d));
            }
        }
    }
        
}
