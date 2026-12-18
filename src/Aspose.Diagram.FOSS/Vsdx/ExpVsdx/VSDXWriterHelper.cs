using System;

namespace Aspose.Diagram.OpenXML
{
    //Write vsdx helper
    class VSDXWriterHelper
    {
        private XmlTextWriter m_writer;

        internal VSDXWriterHelper( XmlTextWriter writer)
        {
            m_writer = writer;
        }

        internal void WriteStartElement(String element)
        {
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, element);

        }

        internal void WriteStartElement(int ix)
        {
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttribute(DGConst.IX, ix);

        }

        internal void WriteStartElement(String element,int ix)
        {
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, element);
            m_writer.WriteAttribute(DGConst.IX, ix);
        }
        internal static void WriteNameSpaceAttribute(XmlTextWriter writer)
        {
            writer.WriteAttributeString("xmlns", "http://schemas.microsoft.com/office/visio/2012/main");
            writer.WriteAttributeString("xmlns:r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            writer.WriteAttributeString("xml:space", "preserve");
        }
    }
}
