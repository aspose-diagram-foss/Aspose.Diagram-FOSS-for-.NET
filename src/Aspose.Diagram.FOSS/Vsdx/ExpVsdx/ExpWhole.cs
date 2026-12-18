using System.IO;

namespace Aspose.Diagram.OpenXML
{
    internal class ExpWhole
    {
        internal static void WriteToZip(Diagram diagram, Stream stream,SaveFileFormat format)
        {

            ExpWholeImpl expImpl = new ExpWholeImpl(diagram, stream,format);
            expImpl.Write();
        }

    }

}
