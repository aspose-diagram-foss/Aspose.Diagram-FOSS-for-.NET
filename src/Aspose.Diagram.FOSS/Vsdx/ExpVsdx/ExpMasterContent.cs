namespace Aspose.Diagram.OpenXML
{
    class ExpMasterContent
    {
        private Master m_master;
        private XmlTextWriter m_writer;
        internal ExpMasterContent(Master master, XmlTextWriter writer)
        {
            m_master = master;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement("MasterContents");
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            WriteShapes();


            m_writer.WriteEndElement();


        }

        private void WriteShapes()
        {
            m_writer.WriteStartElement(ShapeConst.Shapes);
            foreach (Shape shape in m_master.Shapes)
            {
                ExpShape expShape = new ExpShape(shape, m_writer);
                expShape.Write();
            }

            m_writer.WriteEndElement();

        }

    }
}
