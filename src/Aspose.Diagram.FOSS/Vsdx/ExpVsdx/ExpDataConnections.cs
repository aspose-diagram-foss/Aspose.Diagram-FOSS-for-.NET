namespace Aspose.Diagram.OpenXML
{
    class ExpDataConnections
    {
        private DataConnectionCollection m_datas;
        private XmlTextWriter m_writer;
        internal ExpDataConnections(DataConnectionCollection datas, XmlTextWriter writer)
        {
            m_datas = datas;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement(DiagramConst.DataConnections);
            m_writer.WriteAttribute(DiagramConst.NextID,m_datas.NextID);
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            foreach (DataConnection data in this.m_datas)
            {
                new ExpDataConnection(data, m_writer).Write();
            }

            m_writer.WriteEndElement();
        }


    }
}
