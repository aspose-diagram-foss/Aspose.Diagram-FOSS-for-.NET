namespace Aspose.Diagram.OpenXML
{
    class ExpConnection
    {
        private Connection m_connection;
        private XmlTextWriter m_writer;
        internal ExpConnection(Connection cn, XmlTextWriter writer)
        {
            m_connection = cn;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.ConnectionConst.Connection);
            m_writer.WriteAttribute(DGConst.IX, m_connection.IX);
            if (m_connection.Name.Length > 0)
            {
                m_writer.WriteAttributeString(VsdxConst.N, m_connection.Name);
            }
            else
            {
                m_writer.WriteAttributeString(VsdxConst.N, m_connection.NameU);
            }
            WriteX();
            WriteY();
            WriteDirX();
            WriteDirY();
            WriteType();
            WriteAutoGen();
            WritePrompt();
            m_writer.WriteEndElement();
        
        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.X, m_connection.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.Y, m_connection.Y);
        }

        internal void WriteDirX()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.DirX, m_connection.DirX);
        }
        internal void WriteDirY()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.DirY, m_connection.DirY);
        }
        internal void WriteType()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.Type, m_connection.Type.Ufe,(int)m_connection.Type.Value);
        }
        internal void WriteAutoGen()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.AutoGen, m_connection.AutoGen);
        }
        internal void WritePrompt()
        {
            m_writer.SaveValue(DGConst.ConnectionConst.Prompt, m_connection.Prompt);
        }
    }
}
