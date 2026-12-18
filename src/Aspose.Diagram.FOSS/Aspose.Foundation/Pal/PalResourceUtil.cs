using System.IO;
using System.Reflection;
using System.Net;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.Pal
{
  internal  class PalResourceUtil
    {
        
      internal static byte[] GetXmlCharType()
      {
          Stream resourceStream = PalResourceUtil.GetResourceStream("Aspose.Diagram.Aspose.Foundation.Pal.AsposeXmlCharType.bin");
          return PalStreamUtil.CopyStreamToByteArray(resourceStream, true);
      }
      
      internal static Stream GetResourceStream(string fileName)
      {
          return Assembly.GetExecutingAssembly().GetManifestResourceStream(fileName);
      }
      
    }
}
