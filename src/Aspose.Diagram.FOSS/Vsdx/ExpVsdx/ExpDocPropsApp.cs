namespace Aspose.Diagram.OpenXML
{
    internal class ExpDocPropsApp
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        internal ExpDocPropsApp(Diagram diagram,XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
        }

        internal void Write()
        {
            DocumentProperties dps = m_diagram.DocumentProps;
            m_writer.WriteStartDocument(true);

            m_writer.WriteStartElement("Properties");
            m_writer.WriteAttributeString("xmlns", null, "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties");
            m_writer.WriteAttributeString("xmlns", "vt", null, "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");

            m_writer.WriteElementString("Application", "Microsoft Visio");



            m_writer.WriteElementString("AppVersion", "15.0000");

            m_writer.WriteElementString("Template", dps.Template);
            m_writer.WriteElementString("Manager", dps.Manager);
            m_writer.WriteElementString("Company", dps.Company);

            m_writer.WriteElementString("HyperlinkBase", dps.HyperlinkBase);


            m_writer.WriteEndElement(); // end of root element      
            m_writer.WriteEndDocument();
            m_writer.Flush();
        }
    }
}
