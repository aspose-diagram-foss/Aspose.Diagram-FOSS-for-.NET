namespace Aspose.Diagram.OpenXML
{
    class ExpConnectionABCD
    {
        private ConnectionABCD m_connection;
        private XmlTextWriter m_writer;
        internal ExpConnectionABCD(ConnectionABCD cn, XmlTextWriter writer)
        {
            m_connection = cn;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_connection.IX);

            WriteX();
            WriteY();
            WriteA();
            WriteB();
            WriteC();
            WriteD();
            m_writer.WriteEndElement();
        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.X, m_connection.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.Y, m_connection.Y);
        }

        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.A, m_connection.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.B, m_connection.B);
        }

        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.C, m_connection.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.ConnectionABCDConst.D, m_connection.D);
        }
    }
}
