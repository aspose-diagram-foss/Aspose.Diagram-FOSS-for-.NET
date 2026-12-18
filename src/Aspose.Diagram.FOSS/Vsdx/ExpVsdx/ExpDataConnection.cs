namespace Aspose.Diagram.OpenXML
{
    class ExpDataConnection
    {
        private DataConnection m_data;
        private XmlTextWriter m_writer;
        internal ExpDataConnection(DataConnection data, XmlTextWriter writer)
        {
            m_data = data;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DataConnectionConst.DataConnection);
            SaveAttributes();
            m_writer.WriteEndElement();
        }


        #region WriteDataConnection

        private void SaveAttributes()
        {
            m_writer.WriteAttribute(DataConnectionConst.ID, m_data.ID);
            m_writer.WriteAttributeString(DataConnectionConst.FileName, m_data.FileName);
            m_writer.WriteAttributeString(DataConnectionConst.ConnectionString, m_data.ConnectionString);
            m_writer.WriteAttributeString(DataConnectionConst.Command, m_data.Command);
            m_writer.WriteAttribute(DataConnectionConst.Timeout, m_data.Timeout);
            m_writer.WriteBoolAttribute(DataConnectionConst.AlwaysUseConnectionFile, m_data.AlwaysUseConnectionFile);
        }
      
        #endregion
    }
}
