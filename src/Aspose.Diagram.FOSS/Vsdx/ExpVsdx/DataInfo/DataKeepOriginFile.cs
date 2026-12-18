using System.IO;
using System.IO.Compression;

namespace Aspose.Diagram.OpenXML
{
  class DataKeepOriginFile
  {
    internal void LoadData(Stream s)
    {
        long len = s.Length;
        if (len > int.MaxValue)
            throw new DiagramException("File Size is too large to process...");

        int ilen = (int)len;

        data = new MemoryStream(ilen);

        byte[] buffer = new byte[1024];
        int readLen;
        do
        {
            readLen = s.Read(buffer, 0, buffer.Length);
            data.Write(buffer, 0, readLen);
        }
        while (readLen > 0);


        data.Position = 0;

        //position will be the end
        zFile = new ZipArchive(data, ZipArchiveMode.Read, true);
    }

    internal Stream data = null;
    internal ZipArchive zFile = null;

    internal void Close()
    {
        data = null;
    }
   
  }
}
