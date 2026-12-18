using System.IO;

namespace Aspose.Diagram.Pal
{
    internal class PalStreamUtil
    {
        internal static byte[] CopyStreamToByteArray(Stream stream,bool close)
        {
            int length = (int)stream.Length;
            byte[] data = null;
            if (length == 0)
            {
                if(stream.CanSeek)
                    stream.Position = 0;
                data = new byte[4096];
                MemoryStream dest = new MemoryStream();
                while (true)
                {
                    int size = stream.Read(data, 0, data.Length);
                    if (size > 0)
                    {
                        dest.Write(data, 0, size);
                    }
                    else
                    {
                        break;
                    }
                }
                return dest.ToArray();
            }else
            {
                data = new byte[length];
                if (stream.CanSeek)
                    stream.Position = 0;
                stream.Read(data, 0, length);
            }
         
            if(close)
                stream.Close();
            return data;
        }
    }
}
