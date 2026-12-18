using System;
using System.IO;
using Aspose.Diagram.Internal.Rendering;


namespace Aspose.Diagram.Images
{
    /// <summary>
    /// Utility functions to deal with images.
    /// </summary>
    internal class ImageUtil
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private ImageUtil()
        {
        }

        public static ImageTypeCore GetImageType(byte[] data)
        {
            if ((data == null) || (data.Length == 0))
                return ImageTypeCore.Unknown;

            try
            {
            if (IsStandardMetafile(data))
                return ImageTypeCore.Wmf;

            if (IsPlaceableMetafile(data))
                return ImageTypeCore.Wmf;

            if (IsEmf(data))
                return ImageTypeCore.Emf;

            if (IsJpeg(data))
                return ImageTypeCore.Jpeg;

            if (IsPng(data))
                return ImageTypeCore.Png;

            if (IsBmp(data))
                return ImageTypeCore.Bmp;

            if (IsPict(data))
                return ImageTypeCore.Pict;

            if (IsGif(data))
                return ImageTypeCore.Gif;

            if (IsTiff(data))
                return ImageTypeCore.Tiff;
            }
            catch (Exception)
            {
                // FIX 4996. Just ignore all unexpected troubles recognizing the image type.
            }

            return ImageTypeCore.Unknown;
        }


        public static ImageTypeCore GetImageType(Stream stream)
        {
            stream.Position = 0;

            byte[] data = new byte[64];
            stream.Read(data, 0, data.Length);

            stream.Position = 0;
            return GetImageType(data);
        }
            public static string ImageTypeToString(ImageTypeCore imageType)
        {
            switch (imageType)
            {
                case ImageTypeCore.Bmp:
                    return "bmp";
                case ImageTypeCore.Emf:
                    return "emf";
                case ImageTypeCore.Jpeg:
                    return "jpeg";
                case ImageTypeCore.Png:
                    return "png";
                case ImageTypeCore.Wmf:
                    return "wmf";
                case ImageTypeCore.Pict:
                    return "pict";
                case ImageTypeCore.Gif:
                    return "gif";
                case ImageTypeCore.Tiff:
                    return "tiff";
                default:
                    return "";
            }
        }

        /// <summary>
        /// Returns true if this image is a Tiff.
        /// </summary>
        public static bool IsTiff(byte[] data)
        {
            return TiffDataReader.IsTiff(data);
        }

        /// <summary>
        /// Returns true if this image is a Jpeg
        /// Will detect Jfif and Exif files as jpeg.
        /// </summary>
        public static bool IsJpeg(byte[] data)
        {
            //Debug.Assert(data != null);

            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                uint soi = reader.ReadUInt16();
                if (soi != 0xd8ff)
                    return false;

                return true;
            }
        }

        /// <summary>
        /// http://www.libpng.org/pub/png/spec/iso/index-object.html
        /// </summary>
        public static bool IsPng(byte[] data)
        {
            //Debug.Assert(data != null);

            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                uint b1 = reader.ReadUInt32();
                if (b1 != 0x474e5089)
                    return false;

                uint b2 = reader.ReadUInt32();
                if (b2 != 0x0a1a0a0d)
                    return false;

                return true;
            }
        }

        /// <summary>
        /// Returns true if this image is a Bmp
        /// Also here is a good description of OS/2 BMP headers:
        ///   http://www.fileformat.info/format/os2bmp/egff.htm
        /// </summary>
        /// <dev>
        /// Here are several supported headers. (Are they going to invent any more?)
        /// BITMAPINFOHEADER - 0x28
        /// BITMAPV4HEADER - 0x6C
        /// BITMAPV5HEADER - 0x7C
        /// OS/2 1.x BMP header - 0x0C
        /// OS/2 2.x BMP header - 0xF0 (? - saw in our docs)
        /// </dev>
        public static bool IsBmp(byte[] data)
        {
            ////Debug.Assert(data != null);

            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                // "BM" as the first two bytes.
                // We don't recognize other signatues as well as Windows 1.x device dependent bitmaps (DDB).
                uint sig = reader.ReadUInt16();
                if (sig != 0x4d42)
                    return false;

                // Full file size if non-zero. This can be zero in files, means not specified.
                uint fileSize = reader.ReadUInt32();

                // Reserved and should be zero in Windows. In OS/2 there are two hot-spot coordinates.
                // Let's don't check this otherwise we would have to guess what format version it is.
                reader.ReadUInt32();

                // I saw a file with image failing this condition. See #4899.
                // Do we need a more precise test? First guess is no, since we hadn't trouble before #4899.
                uint dataOffset = reader.ReadUInt32();
                if ((fileSize != 0) && (dataOffset > fileSize))
                    return false;

                // At this point we have read first 14 bytes which are the BITMAPFILEHEADER.
                // Bitmap info header size.
                // The very minimum it can be is 12 bytes (0x0C) for OS/2 v1.x.
                // If it is greater, then next minimum is 16 (0x10) since the last mandatory field is BPP.
                // Before reading any further field this length should be checked to properly handle OS/2 BMPs.
                const uint bmihOS21xSize = 0x0C;
                const uint bmihMinOtherThenOS21xSize = 0x10;

                uint bmihSize = reader.ReadUInt32();
                bool isOS21x = (bmihSize == bmihOS21xSize);

                if (!isOS21x && (bmihSize < bmihMinOtherThenOS21xSize))
                    return false;

                // Width and height.
                // In OS/2 1.x they are unsigned 16 bits long each. In OS/2 2.x - unsigned 32 bits.
                // In Windows always signed 32 bits.
                if (isOS21x)
                {
                    reader.ReadUInt32();
                }
                else
                {
                    reader.ReadInt32();
                    reader.ReadInt32();
                }

                // Planes. Seems to be always 1 in any BMP dialect.
                uint planes = reader.ReadUInt16();
                if (planes != 1)
                    return false;

                // Bits per pixel value is restricted to this subset.
                uint bitsPerPixel = reader.ReadUInt16();
                if ((bitsPerPixel != 1) && (bitsPerPixel != 4) && (bitsPerPixel != 8) && (bitsPerPixel != 16) &&
                    (bitsPerPixel != 24) && (bitsPerPixel != 32))
                    return false;

                // If you suggest reading and checking more be aware of possible header size variations.

                return true;
            }
        }

        /// <summary>
        /// Returns true if this image is a Gif
        /// </summary>
        public static bool IsGif(byte[] data)
        {
            //Debug.Assert(data != null);

            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);
                int sig = reader.ReadInt32() & 0x00FFFFFF;
                return (sig == 0x00464947); // 'GIF'
            }
        }

        /// <summary>
        /// http://www.fileformat.info/format/macpict/
        /// </summary>
        public static bool IsPict(byte[] data)
        {

            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                // This is 16 byte size of the image. It is lame.
                // We've seen files longer than 64k. This value is simply a truncation of 32 bit.
                reader.ReadUInt16();

                // Top, left, bottom, right (big-endian).
                // Documentation says left, top, right, bottom, but stupid Mac stores y first, then x. Perverts.
                reader.ReadUInt16();
                reader.ReadUInt16();
                reader.ReadUInt16();
                reader.ReadUInt16();

                int versionOperator = BitUtil.SwapUInt16(reader.ReadUInt16());
                // This is PICT V1.0
                if (versionOperator == 0x0111)
                    return true;

                if (versionOperator == 0x0011)
                {
                    int versionNumber = BitUtil.SwapUInt16(reader.ReadUInt16());
                    if (versionNumber == 0x02ff)
                        return true;
                }

                return false;
            }
        }

       

        /// <summary>
        /// Returns true if this image is a non-placeable WML.
        /// 
        /// </summary>
        public static bool IsStandardMetafile(byte[] imageBytes)
        {
            //Debug.Assert(imageBytes != null);

            using (MemoryStream imageStream = new MemoryStream(imageBytes))
            {
                BinaryReader reader = new BinaryReader(imageStream);

                // Type of metafile (0=memory, 1=disk)
                int type = reader.ReadInt16();
                if ((type != 0) && (type != 1))
                    return false;

                // Size of header in WORDS (always 9) 
                int headerSize = reader.ReadInt16();
                if (headerSize != 9)
                    return false;

                // Version of Microsoft Windows used 
                reader.ReadInt16();

                // Total size of the metafile in WORDs 
                reader.ReadInt32();

                // Number of objects in the file 
                reader.ReadInt16();

                // The size of largest record in WORDs 
                reader.ReadInt32();

                // Not Used (always 0)
                int unused = reader.ReadInt16();
                if (unused != 0)
                    return false;

                return true;
            }
        }

        /// <summary>
        /// Returns true if this image is a placeable WMF.
        /// </summary>
        public static bool IsPlaceableMetafile(byte[] imageBytes)
        {
            ////Debug.Assert(imageBytes != null);

            using (MemoryStream imageStream = new MemoryStream(imageBytes))
            {
                BinaryReader reader = new BinaryReader(imageStream);

                // Magic number (always 9AC6CDD7h)
                uint key = reader.ReadUInt32();
                if (key != 0x9AC6CDD7)
                    return false;

                // Metafile HANDLE number (always 0)
                int handle = reader.ReadInt16();
                if (handle != 0)
                    return false;

                return true;
            }
        }

        

        /// <summary>
        /// Returns true if the image is a EMF metafile.
        /// </summary>
        public static bool IsEmf(byte[] imageBytes)
        {
            //Debug.Assert(imageBytes != null);

            using (MemoryStream imageStream = new MemoryStream(imageBytes))
            {
                BinaryReader reader = new BinaryReader(imageStream);

                // For the EMF header record this value is always 00000001h
                uint recordType = reader.ReadUInt32();
                if (recordType != 1)
                    return false;

                // Signature ID (always 0x464D4520)
                reader.BaseStream.Position = 40;
                uint signature = reader.ReadUInt32();
                if (signature != 0x464D4520)
                    return false;

                return true;
            }
        }
        
       
       

        /// <summary>
        ///Repair a DIB-bitmap with a BMP header.
        /// </summary>
        public static byte[] RepairBmpHeader(byte[] data)
        {
            byte[] result = new byte[data.Length];
            Array.Copy(data, 0, result, 0, result.Length);
            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryReader reader = new BinaryReader(stream);

                // "BM" as the first two bytes.
                // We don't recognize other signatues as well as Windows 1.x device dependent bitmaps (DDB).
                uint sig = reader.ReadUInt16();
                if (sig != 0x4d42)
                    return result;

                // Full file size if non-zero. This can be zero in files, means not specified.
                uint fileSize = reader.ReadUInt32();

                // Reserved and should be zero in Windows. In OS/2 there are two hot-spot coordinates.
                // Let's don't check this otherwise we would have to guess what format version it is.
                reader.ReadUInt32();

                // I saw a file with image failing this condition. See #4899.
                // Do we need a more precise test? First guess is no, since we hadn't trouble before #4899.
                uint dataOffset = reader.ReadUInt32();
                if ((fileSize != 0) && 
                    (dataOffset > fileSize || (data[0x0a] ==0x36 && data[0x0c] != 0))) //most be0x36 net53362
                {
                    result[11] = 0;
                    result[12] = 0;
                    return result;
                }

                return result;
            }
        }

            

        private static readonly byte[] PNG_SIGNATURE = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        public static byte[] ExtractPngFromBytes(byte[] data)
        {

            int position = 0;

            while (position < data.Length - PNG_SIGNATURE.Length)
            {
                if (IsSequenceEqual(data, position, PNG_SIGNATURE))
                {
                    int endPosition = data.Length;
                    //int endPosition = FindPngEnd(data, position);
                    if (endPosition > position)
                    {
                        int pngLength = endPosition - position;
                        //int pngLength = endPosition - position + IEND_CHUNK.Length;
                        byte[] pngData = new byte[pngLength];
                        Array.Copy(data, position, pngData, 0, pngLength);

                       
                        return pngData;
                    }
                }
                position++;
            }

            return null;
        }
        

        /// <summary>
        /// 
        /// </summary>
        private static bool IsSequenceEqual(byte[] data, int start, byte[] sequence)
        {
            if (start + sequence.Length > data.Length)
                return false;

            for (int i = 0; i < sequence.Length; i++)
            {
                if (data[start + i] != sequence[i])
                    return false;
            }
            return true;
        }
    }
}
