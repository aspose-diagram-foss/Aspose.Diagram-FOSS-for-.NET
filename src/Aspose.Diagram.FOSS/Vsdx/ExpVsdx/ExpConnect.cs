namespace Aspose.Diagram.OpenXML
{
    class ExpConnect
    {
        private Connect m_Connect;
        private XmlTextWriter m_writer;
        internal ExpConnect(Connect connect, XmlTextWriter writer)
        {
            m_Connect = connect;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(ConnectConst.Connect);
            SaveAttributes();          
            m_writer.WriteEndElement();


        }

      
        private void SaveAttributes()
        {
            m_writer.WriteAttribute(ConnectConst.FromSheet, m_Connect.FromSheet);
            m_writer.WriteAttributeString(ConnectConst.FromCell, m_Connect.FromCell);
            m_writer.WriteAttribute(ConnectConst.FromPart, (int)m_Connect.FromPart);
            m_writer.WriteAttribute(ConnectConst.ToSheet, m_Connect.ToSheet);
            m_writer.WriteAttributeString(ConnectConst.ToCell, m_Connect.ToCell);
            m_writer.WriteAttribute(ConnectConst.ToPart, (int)m_Connect.ToPart);

        
        }

     
    }
}
