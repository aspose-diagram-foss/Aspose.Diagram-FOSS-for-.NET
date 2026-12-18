namespace Aspose.Diagram.OpenXML
{
    class ExpInfiniteLine
    {
        private InfiniteLine m_line;
        private XmlTextWriter m_writer;
        internal ExpInfiniteLine(InfiniteLine line, XmlTextWriter writer)
        {
            m_line = line;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.InfiniteLine);
            m_writer.WriteAttribute(DGConst.IX, m_line.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_line.Del);
            WriteX();
            WriteY();
            WriteA();
            WriteB();
            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_line.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_line.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_line.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_line.B);
        }
        #endregion
    }
}
