namespace Aspose.Diagram.OpenXML
{
    class ExpPageContent
    {
        private Diagram m_diagram;
        private Page m_page;
        private XmlTextWriter m_writer;
        internal ExpPageContent(Diagram diagram,Page page, XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_page = page;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement("PageContents");
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            WriteShapes();
            WriteConnects();
            m_writer.WriteEndElement();


        }
        private void WriteConnects()
        {
            if (m_page.Connects.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(ConnectConst.Connects);
            foreach (Connect connect in m_page.Connects)
            {
                ExpConnect expConnect = new ExpConnect(connect, m_writer);
                expConnect.Write();
            }
            m_writer.WriteEndElement();
        }
        private void WriteShapes()
        {
            int count = m_page.Shapes.Count;

            m_writer.WriteStartElement(ShapeConst.Shapes);
            for (int i = 0; i < count; i++)
            {
                ExpShape expShape = new ExpShape(m_page.Shapes[i], m_writer);
                expShape.Write();
            }

            m_writer.WriteEndElement();

        }
       
    }
}
