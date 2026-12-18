using System;


namespace Aspose.Diagram.OpenXML
{
    internal class ExpDocPropsCore
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        internal ExpDocPropsCore(Diagram diagram,XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
        }

        internal void Write()
        {
            m_writer.WriteStartDocument(true);

            m_writer.WriteStartElement("cp:coreProperties");
            m_writer.WriteAttributeString("xmlns", "cp", null, "http://schemas.openxmlformats.org/package/2006/metadata/core-properties");
            m_writer.WriteAttributeString("xmlns", "dc", null, "http://purl.org/dc/elements/1.1/");
            m_writer.WriteAttributeString("xmlns", "dcterms", null, "http://purl.org/dc/terms/");
            m_writer.WriteAttributeString("xmlns", "dcmitype", null, "http://purl.org/dc/dcmitype/");
            m_writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
           DocumentProperties dps = m_diagram.DocumentProps;

            m_writer.WriteElementString("dc:title", dps.Title);
            m_writer.WriteElementString("dc:subject", dps.Subject);
            m_writer.WriteElementString("dc:creator", dps.Creator);
            m_writer.WriteElementString("cp:keywords", dps.Keywords);
            m_writer.WriteElementString("dc:description", dps.Desc);

            if (dps.TimePrinted > DateTime.MinValue)
            {
                m_writer.WriteStartElement("cp:lastPrinted", null);
                m_writer.WriteString(MiscUtils.ToUTCString(((DateTime)dps.TimePrinted)));
                m_writer.WriteEndElement();
            }

            if (dps.TimeCreated > DateTime.MinValue)
            {
                m_writer.WriteStartElement("dcterms:created", null);
                m_writer.WriteAttributeString("xsi:type", null, "dcterms:W3CDTF");
                m_writer.WriteString(MiscUtils.ToUTCString(((DateTime)dps.TimeCreated)));
                m_writer.WriteEndElement();
            }

            
            m_writer.WriteStartElement("dcterms:modified", null);
            m_writer.WriteAttributeString("xsi:type", null, "dcterms:W3CDTF");
            m_writer.WriteString(MiscUtils.ToUTCString(((DateTime)DateTime.Now)));
            m_writer.WriteEndElement();

            m_writer.WriteElementString("cp:category", dps.Category);

            //default
            if (dps.Language != null && dps.Language.Length > 0)
            {
                m_writer.WriteElementString("dc:language", dps.Language);
            }
            else
            {
                m_writer.WriteElementString("dc:language", "en-US");
            }

            m_writer.WriteEndElement(); // end of root element
            m_writer.WriteEndDocument();
            m_writer.Flush();
        }
    }
}
