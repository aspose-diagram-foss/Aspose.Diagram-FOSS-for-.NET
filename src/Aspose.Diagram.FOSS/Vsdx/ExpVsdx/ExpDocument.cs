namespace Aspose.Diagram.OpenXML
{
    /// <summary>
    /// Write Document for vsdx
    /// </summary>
    class ExpDocument
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        internal ExpDocument(Diagram diagram,XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
        }
        internal void Write()
        {

            m_writer.WriteStartDocument(false);

            m_writer.WriteStartElement(DiagramConst.Document);
            WriteRootAttr();

            WriteDocumentSettings();
            WriteColors();
            WriteFaceNames();
            WriteStyleSheets();
            WriteDocumentSheet();
            WriteHeaderFooter();
            WriteEventItems();
            m_writer.WriteEndElement(); // end of root element
            m_writer.WriteEndDocument();

            m_writer.Flush();
        }

        private void WriteRootAttr()
        {
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);

        }
        private void WriteDocumentSheet()
        {
            ExpDocumentSheet expDoc = new ExpDocumentSheet(m_diagram.DocumentSheet, m_writer);
            expDoc.Write();

        }
        private void WriteDocumentSettings()      
        {
            ExpDocumentSettings expDcs = new ExpDocumentSettings(m_diagram.DocumentSettings,m_writer);
            expDcs.Write();
        
        }
        private void WriteColors()
        {
            m_writer.WriteStartElement(DiagramConst.Colors);
            foreach (ColorEntry colorEntry in m_diagram.Colors)
            {
                ExpColorEntry expColorEntry = new ExpColorEntry(colorEntry,m_writer);
                expColorEntry.Write();
            }
            m_writer.WriteEndElement();
        }
        private void WriteEventItems()
        {
            if (m_diagram.EventItems.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(DiagramConst.EventList);
            foreach (EventItem item in m_diagram.EventItems)
            {
                ExpEventItem expItem = new ExpEventItem(item, m_writer);
                expItem.Write();
            }

            m_writer.WriteEndElement();

        }
        private void WriteHeaderFooter()      
        {
            if (m_diagram.HeaderFooter.IsDefault)
            {
                return;
            }
            ExpHeaderFooter exphf = new ExpHeaderFooter(m_diagram.HeaderFooter, m_writer);
            exphf.Write();
        
        }
         

        private void WriteFaceNames()
        {
            m_writer.WriteStartElement(DiagramConst.FaceNames);
            foreach (Font font in m_diagram.Fonts)
            {
                ExpFont expFont = new ExpFont(font,m_writer);
                expFont.Write();
            }
            m_writer.WriteEndElement();
        }

        private void WriteStyleSheets()
        {
            m_writer.WriteStartElement(DiagramConst.StyleSheets);
            foreach (StyleSheet styleSheet in m_diagram.StyleSheets)
            {
                ExpStyleSheet expStyleSheet = new ExpStyleSheet(styleSheet,m_writer);
                expStyleSheet.Write();
            }

            m_writer.WriteEndElement();
        }
    }
}
