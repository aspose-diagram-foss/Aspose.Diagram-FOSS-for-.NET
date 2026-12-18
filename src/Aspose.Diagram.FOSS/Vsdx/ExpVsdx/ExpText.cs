namespace Aspose.Diagram.OpenXML
{
    class ExpText
    {
        private Text m_text;
        private XmlTextWriter m_writer;
        internal ExpText(Text text, XmlTextWriter writer)
        {
            m_text = text;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DGConst.TextConst.Text);

            m_writer.WriteRaw(m_text.Value.Text);

            m_writer.WriteEndElement();
        }


        #region WriteText
      
        #endregion
    }
}
