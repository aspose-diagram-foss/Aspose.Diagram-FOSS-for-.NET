namespace Aspose.Diagram.OpenXML
{
    class ExpColorEntry
    {
        private ColorEntry m_colorEntry;
        private XmlTextWriter m_writer;
        internal ExpColorEntry(ColorEntry colorEntry, XmlTextWriter writer)
        {
            m_colorEntry = colorEntry;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DiagramConst.ColorEntry);
            SaveAttributes();
            m_writer.WriteEndElement();
        }


        private void SaveAttributes()
        {
            m_writer.WriteAttribute(DiagramConst.IX, m_colorEntry.IX);
            m_writer.WriteAttributeString(DiagramConst.RGB, MiscUtils.ColorToString(m_colorEntry.Color));
        }




    }
}
