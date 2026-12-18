namespace Aspose.Diagram.OpenXML
{
    class ExpFont
    {
        private Font m_font;
        private XmlTextWriter m_writer;
        internal ExpFont(Font font,XmlTextWriter writer)
        {
            m_font = font;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DiagramConst.FaceName);
            SaveAttributes();
            m_writer.WriteEndElement();
        }


        private void SaveAttributes()
        {
            m_writer.WriteAttribute(DiagramConst.ID, m_font.ID);
            m_writer.WriteAttributeString(DiagramConst.NameU, m_font.Name);
            m_writer.WriteAttributeString(DiagramConst.Name, m_font.Name);
            m_writer.WriteAttributeString(DiagramConst.UnicodeRanges, m_font.UnicodeRanges);
            m_writer.WriteAttributeString(DiagramConst.CharSets, m_font.CharSets);
            m_writer.WriteAttributeString(DiagramConst.Panos, m_font.Panos);
            m_writer.WriteAttribute(DiagramConst.Flags, m_font.Flags);
        }




    }
}
