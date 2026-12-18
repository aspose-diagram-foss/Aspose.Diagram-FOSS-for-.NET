using Aspose.Diagram.Pal;
using System;
using System.Drawing;
using System.Globalization;
using System.IO;


namespace Aspose.Diagram
{
    internal abstract class MiscUtils
    {
        #region Private fields
		#endregion

		#region Public Constructors 
        public MiscUtils()
		{
		}
		#endregion

		#region Public properties
        
		#endregion

		#region Public methods

        public static DateTime StrToDate(string date, DateTime default_)
        {
            if (EmptyOrNull(date))
                return default_;

            return DateTime.Parse(date);
        }



        public static DateTime ParseUTC(string value)
        {
            try
            {
                if (value[value.Length - 1] == 'Z')
                {
                    value = value.Substring(0, value.Length - 1);
                }
                DateTime dt = DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
                DateTime ret = DateTime.SpecifyKind(dt, DateTimeKind.Utc);
                return ret;
             }
            catch (Exception)
            {
                return new DateTime();
            }
}

        internal static string ToUTCString(DateTime time)
        {
            return time.ToUniversalTime().ToString(@"yyyy-MM-dd\THH:mm:ss\Z", System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string DateToIsoString(DateTime date)
        {
            return date.ToString("s");
        }

        public static bool EmptyOrNull(string str)
        {
            if (str == "" || str == null)
                return true;
            else
                return false;
        }

        public static string Version(long num)
        {
            long ver = num;
            long build = ver & 0xFFFF; //0 - 16 bit
            long revision = (ver >> 16) & 0x1F;//16 - 20 bit
            long minor = (ver >> 21) & 0x1F;//21 - 25
            long major = (ver >> 26) & 0x1F;//26-30

            return major.ToString() + "." + minor.ToString() + "." + revision.ToString() + "." + build.ToString();
        }

        public static long Version(string str)
        {
            long ret = 0;
            try
            {
                string[] arr = str.Split('.');

                long build = long.Parse(arr[3]); //0 - 16 bit
                long revision = long.Parse(arr[2]) << 16;//16 - 20 bit
                long minor = long.Parse(arr[1]) << 21;//21 - 25
                long major = long.Parse(arr[0]) << 26; ;//26-30

                ret = build | revision | minor | major;
            }
            catch (Exception)
            {
               
            }
            return ret;
        }

        public static byte[] Base64ToByteArray(string str)
        {
            byte[] ret = null;
            if (str != null)
                ret = Convert.FromBase64String(str);
            return ret;
        }

        public static string ByteArrayToBase64(byte[] arr)
        {
            string ret = "";
            if (arr != null)
                ret =  Convert.ToBase64String(arr);
            return ret;
        }

        /// <summary>
        /// Color from string
        /// </summary>
        /// <param name="strColor">It is format RGB="#00FFFF"</param>
        /// <returns></returns>
        public static Color ColorFromString(string strColor)
        {
            if (string.IsNullOrEmpty(strColor))
                return System.Drawing.Color.Empty;

            if (!strColor.StartsWith("#"))
            {
                return System.Drawing.Color.FromName(strColor);
            }

            string hex = strColor.TrimStart('#');
            if (hex.Length == 3)
            {
                hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
            }

            if (hex.Length == 6 && int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out int rgb))
            {
                return System.Drawing.Color.FromArgb(255, (rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
            }

            return System.Drawing.Color.Empty;
        }

        public static string ColorToString(Color color)
        {
            // cast to byte for java, java cannot support unsigned byte
            string ret = "#" + ((byte)color.R).ToString("X2") + ((byte)color.G).ToString("X2") + ((byte)color.B).ToString("X2");
            return ret;
        }

        public static string GuidToString(Guid guid)
        {
            return guid.ToString("B").ToUpper();
        }

        public static string DoubleToString(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        

        public static MeasureConst MeasureFromString(string str)
        {
            MeasureConst ret = MeasureConst.Undefined;
            switch (str)
            {
                case MeasureConstS.Undefined:
                    ret = MeasureConst.Undefined;
                    break;
                case MeasureConstS.AC:
                    ret = MeasureConst.AC;
                    break;
                case MeasureConstS.C:
                    ret = MeasureConst.C;
                    break;
                case MeasureConstS.C_D:
                    ret = MeasureConst.C_D;
                    break;
                case MeasureConstS.CM:
                    ret = MeasureConst.CM;
                    break;
                case MeasureConstS.D:
                    ret = MeasureConst.D;
                    break;
                case MeasureConstS.DL:
                    ret = MeasureConst.DL;
                    break;
                case MeasureConstS.DP:
                    ret = MeasureConst.DP;
                    break;
                case MeasureConstS.DT:
                    ret = MeasureConst.DT;
                    break;
                case MeasureConstS.F_I:
                    ret = MeasureConst.F_I;
                    break;
                case MeasureConstS.FT:
                    ret = MeasureConst.FT;
                    break;
                case MeasureConstS.HA:
                    ret = MeasureConst.HA;
                    break;
                case MeasureConstS.IN:
                    ret = MeasureConst.IN;
                    break;
                case MeasureConstS.IN_F:
                    ret = MeasureConst.IN_F;
                    break;
                case MeasureConstS.KM:
                    ret = MeasureConst.KM;
                    break;
                case MeasureConstS.M:
                    ret = MeasureConst.M;
                    break;
                case MeasureConstS.MI:
                    ret = MeasureConst.MI;
                    break;
                case MeasureConstS.MI_F:
                    ret = MeasureConst.MI_F;
                    break;
                case MeasureConstS.MM:
                    ret = MeasureConst.MM;
                    break;
                case MeasureConstS.NM:
                    ret = MeasureConst.NM;
                    break;
                case MeasureConstS.P:
                    ret = MeasureConst.P;
                    break;
                case MeasureConstS.PT:
                    ret = MeasureConst.PT;
                    break;
                case MeasureConstS.P_PT:
                    ret = MeasureConst.P_PT;
                    break;
                case MeasureConstS.YD:
                    ret = MeasureConst.YD;
                    break;
                case MeasureConstS.AD:
                    ret = MeasureConst.AD;
                    break;
                case MeasureConstS.AM:
                    ret = MeasureConst.AM;
                    break;
                case MeasureConstS.AS:
                    ret = MeasureConst.AS;
                    break;
                case MeasureConstS.DA:
                    ret = MeasureConst.DA;
                    break;
                case MeasureConstS.DEG:
                    ret = MeasureConst.DEG;
                    break;
                case MeasureConstS.RAD:
                    ret = MeasureConst.RAD;
                    break;
                case MeasureConstS.DE:
                    ret = MeasureConst.DE;
                    break;
                case MeasureConstS.ED:
                    ret = MeasureConst.ED;
                    break;
                case MeasureConstS.EH:
                    ret = MeasureConst.EH;
                    break;
                case MeasureConstS.EM:
                    ret = MeasureConst.EM;
                    break;
                case MeasureConstS.ES:
                    ret = MeasureConst.ES;
                    break;
                case MeasureConstS.EW:
                    ret = MeasureConst.EW;
                    break;
                case MeasureConstS.DATE:
                    ret = MeasureConst.DATE;
                    break;
                case MeasureConstS.BOOL:
                    ret = MeasureConst.BOOL;
                    break;
                case MeasureConstS.COLOR:
                    ret = MeasureConst.COLOR;
                    break;
                case MeasureConstS.CY:
                    ret = MeasureConst.CY;
                    break;
                case MeasureConstS.GUID:
                    ret = MeasureConst.GUID;
                    break;
                case MeasureConstS.MULTIDIM:
                    ret = MeasureConst.MULTIDIM;
                    break;
                case MeasureConstS.NUM:
                    ret = MeasureConst.NUM;
                    break;
                case MeasureConstS.NURBS:
                    ret = MeasureConst.NURBS;
                    break;
                case MeasureConstS.PER:
                    ret = MeasureConst.PER;
                    break;
                case MeasureConstS.PNT:
                    ret = MeasureConst.PNT;
                    break;
                case MeasureConstS.POLYLINE:
                    ret = MeasureConst.POLYLINE;
                    break;
                case MeasureConstS.STR:
                    ret = MeasureConst.STR;
                    break;
                default:
                    break;
            }

            return ret;
        }

        public static string StringFromMeasure(MeasureConst ms)
        {
            string ret = ShareConst.Empty;
            switch (ms)
            {
                case MeasureConst.Undefined:
                    ret = ShareConst.Empty;
                    break;
                case MeasureConst.AC:
                    ret = MeasureConstS.AC;
                    break;
                case MeasureConst.C:
                    ret = MeasureConstS.C;
                    break;
                case MeasureConst.C_D:
                    ret = MeasureConstS.C_D;
                    break;
                case MeasureConst.CM:
                    ret = MeasureConstS.CM;
                    break;
                case MeasureConst.D:
                    ret = MeasureConstS.D;
                    break;
                case MeasureConst.DL:
                    ret = MeasureConstS.DL;
                    break;
                case MeasureConst.DP:
                    ret = MeasureConstS.DP;
                    break;
                case MeasureConst.DT:
                    ret = MeasureConstS.DT;
                    break;
                case MeasureConst.F_I:
                    ret = MeasureConstS.F_I;
                    break;
                case MeasureConst.FT:
                    ret = MeasureConstS.FT;
                    break;
                case MeasureConst.HA:
                    ret = MeasureConstS.HA;
                    break;
                case MeasureConst.IN:
                    ret = MeasureConstS.IN;
                    break;
                case MeasureConst.IN_F:
                    ret = MeasureConstS.IN_F;
                    break;
                case MeasureConst.KM:
                    ret = MeasureConstS.KM;
                    break;
                case MeasureConst.M:
                    ret = MeasureConstS.M;
                    break;
                case MeasureConst.MI:
                    ret = MeasureConstS.MI;
                    break;
                case MeasureConst.MI_F:
                    ret = MeasureConstS.MI_F;
                    break;
                case MeasureConst.MM:
                    ret = MeasureConstS.MM;
                    break;
                case MeasureConst.NM:
                    ret = MeasureConstS.NM;
                    break;
                case MeasureConst.P:
                    ret = MeasureConstS.P;
                    break;
                case MeasureConst.PT:
                    ret = MeasureConstS.PT;
                    break;
                case MeasureConst.P_PT:
                    ret = MeasureConstS.P_PT;
                    break;
                case MeasureConst.YD:
                    ret = MeasureConstS.YD;
                    break;
                case MeasureConst.AD:
                    ret = MeasureConstS.AD;
                    break;
                case MeasureConst.AM:
                    ret = MeasureConstS.AM;
                    break;
                case MeasureConst.AS:
                    ret = MeasureConstS.AS;
                    break;
                case MeasureConst.DA:
                    ret = MeasureConstS.DA;
                    break;
                case MeasureConst.DEG:
                    ret = MeasureConstS.DEG;
                    break;
                case MeasureConst.RAD:
                    ret = MeasureConstS.RAD;
                    break;
                case MeasureConst.DE:
                    ret = MeasureConstS.DE;
                    break;
                case MeasureConst.ED:
                    ret = MeasureConstS.ED;
                    break;
                case MeasureConst.EH:
                    ret = MeasureConstS.EH;
                    break;
                case MeasureConst.EM:
                    ret = MeasureConstS.EM;
                    break;
                case MeasureConst.ES:
                    ret = MeasureConstS.ES;
                    break;
                case MeasureConst.EW:
                    ret = MeasureConstS.EW;
                    break;
                case MeasureConst.DATE:
                    ret = MeasureConstS.DATE;
                    break;
                case MeasureConst.BOOL:
                    ret = MeasureConstS.BOOL;
                    break;
                case MeasureConst.COLOR:
                    ret = MeasureConstS.COLOR;
                    break;
                case MeasureConst.CY:
                    ret = MeasureConstS.CY;
                    break;
                case MeasureConst.GUID:
                    ret = MeasureConstS.GUID;
                    break;
                case MeasureConst.MULTIDIM:
                    ret = MeasureConstS.MULTIDIM;
                    break;
                case MeasureConst.NUM:
                    ret = MeasureConstS.NUM;
                    break;
                case MeasureConst.NURBS:
                    ret = MeasureConstS.NURBS;
                    break;
                case MeasureConst.PER:
                    ret = MeasureConstS.PER;
                    break;
                case MeasureConst.PNT:
                    ret = MeasureConstS.PNT;
                    break;
                case MeasureConst.POLYLINE:
                    ret = MeasureConstS.POLYLINE;
                    break;
                case MeasureConst.STR:
                    ret = MeasureConstS.STR;
                    break;
                default:
                    break;
            }

            return ret;
        }

        public static string TypeValueToString(TypeValue typeValue)
        {
            string ret = ShapeConst.ShapeType.Shape;
            switch (typeValue)
            {
                case TypeValue.Undefined:                  
                    ret = ShareConst.Empty;
                    break;
                case TypeValue.Group:
                    ret = ShapeConst.ShapeType.Group;
                    break;
                case TypeValue.Shape:
                    ret = ShapeConst.ShapeType.Shape;
                    break;
                case TypeValue.Guide:
                    ret = ShapeConst.ShapeType.Guide;
                    break;
                case TypeValue.Foreign:
                    ret = ShapeConst.ShapeType.Foreign;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr", typeValue.ToString()));
                    break; 
            }
            return ret;
        }

        public static TypeValue TypeValueFromString(string str)
        {
            TypeValue ret = TypeValue.Group;
            switch (str)
            {
                case ShareConst.Empty:
                    ret = TypeValue.Undefined;
                    break;
                case ShapeConst.ShapeType.Group:
                    ret = TypeValue.Group;
                    break;
                case ShapeConst.ShapeType.Shape:
                    ret = TypeValue.Shape;
                    break;
                case ShapeConst.ShapeType.Guide:
                    ret = TypeValue.Guide;
                    break;
                case ShapeConst.ShapeType.Foreign:
                    ret = TypeValue.Foreign;
                    break;
                default:
                    break;
            }
            return ret;
        }


        public static WindowTypeValue WindowTypeValueFromString(string str)
        {
            WindowTypeValue ret = WindowTypeValue.Drawing;
            switch (str)
            {
                case ShareConst.Empty:
                    ret = WindowTypeValue.Undefined;
                    break;
                case WindowConst.WindowTypeConst.Drawing:
                    ret = WindowTypeValue.Drawing;
                    break;
                case WindowConst.WindowTypeConst.Sheet:
                    ret = WindowTypeValue.Sheet;
                    break;
                case WindowConst.WindowTypeConst.Stencil:
                    ret = WindowTypeValue.Stencil;
                    break;
                case WindowConst.WindowTypeConst.Icon:
                    ret = WindowTypeValue.Icon;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr2", str));
                    break;
            }
            return ret;
        }

        public static string WindowTypeValueToString(WindowTypeValue windowTypeValue)
        {
            string ret = WindowConst.WindowTypeConst.Drawing;
            switch (windowTypeValue)
            {
                case WindowTypeValue.Undefined:
                    ret = ShareConst.Empty;
                    break;
                case WindowTypeValue.Drawing:
                    ret = WindowConst.WindowTypeConst.Drawing;
                    break;
                case WindowTypeValue.Sheet:
                    ret = WindowConst.WindowTypeConst.Sheet;
                    break;
                case WindowTypeValue.Stencil:
                    ret = WindowConst.WindowTypeConst.Stencil;
                    break;
                case WindowTypeValue.Icon:
                    ret = WindowConst.WindowTypeConst.Icon;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr2", windowTypeValue.ToString()));
                    break;
            }
            return ret;
        }

        public static ContainerTypeValue ContainerTypeValueFromString(string str)
        {
            ContainerTypeValue ret = ContainerTypeValue.Document;
            switch (str)
            {
                case ShareConst.Empty:
                    ret = ContainerTypeValue.Undefined;
                    break;
                case WindowConst.ContainerTypeConst.Document:
                    ret = ContainerTypeValue.Document;
                    break;
                case WindowConst.ContainerTypeConst.Page:
                    ret = ContainerTypeValue.Page;
                    break;
                case WindowConst.ContainerTypeConst.Master:
                    ret = ContainerTypeValue.Master;
                    break;
                case WindowConst.ContainerTypeConst.Style:
                    ret = ContainerTypeValue.Style;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr3", str));
                    break;
            }
            return ret;
        }

        public static string ContainerTypeValueToString(ContainerTypeValue containerTypeValue)
        {
            string ret = WindowConst.ContainerTypeConst.Document;
            switch (containerTypeValue)
            {
                case ContainerTypeValue.Undefined:
                    ret = ShareConst.Empty;
                    break;
                case ContainerTypeValue.Document:
                    ret = WindowConst.ContainerTypeConst.Document;
                    break;
                case ContainerTypeValue.Page:
                    ret = WindowConst.ContainerTypeConst.Page;
                    break;
                case ContainerTypeValue.Master:
                    ret = WindowConst.ContainerTypeConst.Master;
                    break;
                case ContainerTypeValue.Style:
                    ret = WindowConst.ContainerTypeConst.Style;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr3", containerTypeValue.ToString()));
                    break;
            }
            return ret;
        }

        public static ForeignType ForeignTypeFromString(string str)
        {
            ForeignType ret = ForeignType.Undefined;

            switch (str)
            {
                case ShareConst.Empty:
                    ret = ForeignType.Undefined;
                    break;
                case DGConst.ForeignDataConst.Object:
                    ret = ForeignType.Object;
                    break;
                case DGConst.ForeignDataConst.EnhMetafile:
                    ret = ForeignType.EnhMetafile;
                    break;
                case DGConst.ForeignDataConst.Metafile:
                    ret = ForeignType.Metafile;
                    break;
                case DGConst.ForeignDataConst.Bitmap:
                    ret = ForeignType.Bitmap;
                    break;
                case DGConst.ForeignDataConst.Ink:
                    ret = ForeignType.Ink;
                    break;
            }
            return ret;
        }

        public static string ForeignTypeToString(ForeignType foreignType)
        {
            string ret = ShareConst.Empty;
            switch (foreignType)
            {
                case ForeignType.Undefined:
                    ret = ShareConst.Empty;
                    break;
                case ForeignType.Object:
                    ret = DGConst.ForeignDataConst.Object;
                    break;
                case ForeignType.EnhMetafile:
                    ret = DGConst.ForeignDataConst.EnhMetafile;
                    break;
                case ForeignType.Metafile:
                    ret = DGConst.ForeignDataConst.Metafile;
                    break;
                case ForeignType.Bitmap:
                    ret = DGConst.ForeignDataConst.Bitmap;
                    break;
                case ForeignType.Ink:
                    ret = DGConst.ForeignDataConst.Ink;
                    break;
            }
            return ret;
        }

        public static CompressionType CompressionTypeFromString(string str)
        {
            CompressionType ret = CompressionType.Undefined;
            switch (str)
            {
                case ShareConst.Empty:
                    ret = CompressionType.Undefined;
                    break;
                case DGConst.ForeignDataConst.GIF:
                    ret = CompressionType.GIF;
                    break;
                case DGConst.ForeignDataConst.JPEG:
                case DGConst.ForeignDataConst.JPG:
                    ret = CompressionType.JPEG;
                    break;
                case DGConst.ForeignDataConst.No:
                case DGConst.ForeignDataConst.None:
                    ret = CompressionType.No;
                    break;
                case DGConst.ForeignDataConst.PNG:
                    ret = CompressionType.PNG;
                    break;
                case DGConst.ForeignDataConst.TIFF:
                    ret = CompressionType.TIFF;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr3", str));
                    break;
            }
            return ret;
        }

        public static string CompressionTypeToString(CompressionType compressionType)
        {
            string ret = ShareConst.Empty;
            switch (compressionType)
            {
                case CompressionType.Undefined:
                    ret = ShareConst.Empty;
                    break;
                case CompressionType.GIF:
                    ret = DGConst.ForeignDataConst.GIF;
                    break;
                case CompressionType.JPEG:
                    ret = DGConst.ForeignDataConst.JPEG;
                    break;
                case CompressionType.No:
                    ret = DGConst.ForeignDataConst.No;
                    break;
                case CompressionType.PNG:
                    ret = DGConst.ForeignDataConst.PNG;
                    break;
                case CompressionType.TIFF:
                    ret = DGConst.ForeignDataConst.TIFF;
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowtypeerr3", compressionType.ToString()));
                    break;
            }
            return ret;
        }

        /// <summary>
        /// Returns true if the value is odd (not even).
        /// </summary>
        public static bool IsOdd(long value)
        {
            return ((value & 0x01) != 0);
        }

        /// <summary>
        /// Integer divide and round up if necessary so the remainder will be zero.
        /// </summary>
        public static int DivUp(long value, int divider)
        {
            long result = value / divider;
            if ((value % divider) != 0)
                result++;
            return (int)result;
        }

        /// <summary>
        /// Rounds up the value to be divisible by divider with zero remainder.
        /// </summary>
        public static int RoundUp(long value, int divider)
        {
            return DivUp(value, divider) * divider;
        }

        /// <summary>
        /// Moves position in the stream to the next boundary of the page of the specified size.
        /// Grows the stream if necessary.
        /// </summary>
        public static void SeekToNextPage(Stream stream, int pageSize)
        {
            int newPos = RoundUp(stream.Position, pageSize);

            if (stream.Length < newPos)
                stream.SetLength(newPos);

            stream.Position = newPos;
        }

        /// <summary>
        /// Copies from the current position in src stream till the end.
        /// Copies into the current position in dst stream.
        /// </summary>
        public static void CopyStream(Stream srcStream, Stream dstStream)
        {
            if (srcStream == null)
                throw new ArgumentNullException("srcStream");
            if (dstStream == null)
                throw new ArgumentNullException("dstStream");

            byte[] buf = new byte[4096];
            while (true)
            {
                int bytesRead = srcStream.Read(buf, 0, buf.Length);
                // Read returns 0 when reached end of stream. Checking for negative too to make it conceptually close to Java.
                if (bytesRead <= 0)
                    break;
                else
                    dstStream.Write(buf, 0, bytesRead);
            }
        }

        internal static void CopyStreamFromSrc(Stream source, Stream dest)
        {
            long position = source.Position;
            byte[] data = new byte[4096];
            while (true)
            {
                int size = source.Read(data, 0, data.Length);
                if (size > 0)
                {
                    dest.Write(data, 0, size);
                }
                else
                {
                    break;
                }
            }
            dest.Seek(0, SeekOrigin.Begin);
            source.Seek(position, SeekOrigin.Begin);
        }

        /// <summary>
        /// If the source stream is a memory stream, then returns it.
        /// Otherwise copies the source into a new memory stream and returns it.
        /// </summary>
        public static MemoryStream CopyStreamIfNotMemory(Stream srcStream)
        {
            if (srcStream is MemoryStream)
            {
                return (MemoryStream)srcStream;
            }
            else
            {
                MemoryStream result = new MemoryStream((int)srcStream.Length);
                CopyStream(srcStream, result);
                return result;
            }
        }

        /// <summary>
        /// Copies a complete stream into a new byte array.
        /// </summary>
        public static byte[] CopyStreamToByteArray(Stream srcStream)
        {
            if (srcStream == null)
                throw new ArgumentNullException("srcStream");

            // RK Casting length to integer to make code autoportable to Java.
            byte[] result = new byte[(int)srcStream.Length];
            using (MemoryStream dstStream = new MemoryStream(result))
            {

                srcStream.Position = 0;
                CopyStream(srcStream, dstStream);
                return result;
            }
        }



        /// <summary>
        /// Returns true if the string is not null and not empty.
        /// We cannot use String.IsNullOrEmpty because it was introduced in .NET 2.0.
        /// </summary>
        public static bool HasChars(string value)
        {
            return (value != null) && (value.Length > 0);
        }



        public static void CheckHasChars(string value, string paramName)
        {
            if (!HasChars(value))
                throw new ArgumentException("The argument cannot be null or empty string.", paramName);
        }

        /// <summary>
        /// Casts a double to int32 in a way that uint32 are "correctly" casted too (they become negative numbers).
        /// </summary>
        public static int CastDoubleToInt(double value)
        {
            long temp = (long)value;
            return (int)temp;
        }


        /// <summary>
        /// Check if the text contains the specified string.
        /// Works both for .NET 2.0 and .NET 1.1
        /// </summary>
        public static bool Contains(string text, string searchStr, bool ignoreCase)
        {
            if (ignoreCase)
            {
                text = text.ToUpper();
                searchStr = searchStr.ToUpper();
            }

            return (text.IndexOf(searchStr) >= 0);
        }



        /// <summary>
        /// Converts hex digit chars 0-9, A-F, a-f to a correspondent digit 0-15.
        /// The code for this function is taken from .NET Uri class using Reflector.
        /// </summary>
        public static int HexCharToDigit(char digit)
        {
            if (digit > '9')
                return (((digit <= 'F') ? (digit - 'A') : (digit - 'a')) + 10);

            return (digit - '0');
        }

        /// <summary>
        /// Checks if a character is a valid hex digit character: 0-9, A-F, or a-f.
        /// </summary>
        public static bool IsHexDigit(char ch)
        {
            return
                ((ch >= '0') && (ch <= '9')) ||
                ((ch >= 'A') && (ch <= 'F')) ||
                ((ch >= 'a') && (ch <= 'f'));
        }



        /// <summary>
        /// Compares strings using case insensitive compare and returns true if they are same.
        /// Use this method because it works for .NET 2.0 and .NET 1.1
        /// </summary>
        public static bool EqualsIgnoreCase(string a, string b)
        {
            return PalString.EqualsIgnoreCase(a, b);
        }



        public static double ParseDouble(string s)
        {
            return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        }


        /// <summary>
        /// Converts the string representation of a number to its double-precision floating-point
        /// number equivalent. A return value indicates whether the conversion succeeded
        /// or failed.Assign NaN to OUT parameter if the conversion failed.
        /// </summary>
        /// <param name="value">A string containing a number to convert.</param>
        /// <param name="result">When this method returns, contains the double-precision floating-point number
        ///  equivalent to the s parameter, if the conversion succeeded, or NaN if the
        ///  conversion failed.</param>
        /// <returns>true if s was converted successfully; otherwise, false.</returns>
        public static bool TryParse(string value, out double result)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            NumberStyles style = NumberStyles.AllowExponent
                                 | NumberStyles.AllowDecimalPoint
                                 | NumberStyles.AllowLeadingSign;


            try
            {
                if (IsNumber(value))
                {
                    result = double.Parse(value.Trim().Replace(",", "."), style, culture);
                    return true;
                }
                else
                {
                    result = double.NaN;
                    return false;
                }
            }
            catch (Exception e)
            {
                result = double.NaN;
                return false;
            }

        }

        public static bool IsNumber(string text)
        {
            if (text == null || text == "")
                return false;
            text = text.Trim();
            if (text.Length == 0)
                return false;
            int point = 0;
            int sci = 0;
            bool numberic = false;
            char decimalPoint = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9')
                {
                    if (text[i] == decimalPoint || text[i] == '.'
                        )
                    {
                        point++;
                        if (point > 1 || text.Length == 1)
                            return false;
                    }
                    else
                    {
                        switch (text[i])
                        {
                            case '-':
                            case '+':
                                if (i != 0 || text.Length == 1)
                                    return false;
                                break;
                            case 'E':
                            case 'e':
                                if (text.Length == 1 || i == 0 || i + 1 >= text.Length)
                                    return false;
                                switch (text[i + 1])
                                {
                                    case '+':
                                    case '-':
                                        if (i + 2 >= text.Length)//not endwith "E+"
                                            return false;
                                        if (!char.IsDigit(text[i + 2]))
                                            return false;
                                        break;
                                    case '0':
                                    case '1':
                                    case '2':
                                    case '3':
                                    case '4':
                                    case '5':
                                    case '6':
                                    case '7':
                                    case '8':
                                    case '9':
                                        break;
                                    default:
                                        return false;

                                }

                                sci++;
                                if (sci > 1)
                                    return false;
                                i++;
                                break;
                            default:
                                if (point != 0)
                                {
                                    return false;
                                }
                                if (text[i] == System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberGroupSeparator[0])
                                {
                                    //the following char must be the digits,
                                    if (i + 3 >= text.Length)
                                        return false;
                                    for (int j = 0; j < 3; j++)
                                    {
                                        if (!char.IsDigit(text[i + 1 + j]))
                                        {
                                            return false;
                                        }
                                    }
                                    i += 3;
                                }
                                else
                                    return false;
                                break;
                        }
                    }
                }
                else
                {
                    numberic = true;
                }
            }
            return numberic;
        }



        public static string LongToString(long val)
        {
            return val.ToString(CultureInfo.InvariantCulture);
        }

        public static string IntToString(int val)
        {
            return val.ToString(CultureInfo.InvariantCulture);
        }

        #endregion

    }
   
}
