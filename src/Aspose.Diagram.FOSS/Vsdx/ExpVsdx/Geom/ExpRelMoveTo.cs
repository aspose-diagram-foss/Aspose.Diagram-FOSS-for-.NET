namespace Aspose.Diagram.OpenXML
{
    class ExpRelMoveTo
    {
        private RelMoveTo m_relmoveto;
        private XmlTextWriter m_writer;
        internal ExpRelMoveTo(RelMoveTo relmoveto, XmlTextWriter writer)
        {
            m_relmoveto = relmoveto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.RelMoveTo);
            m_writer.WriteAttribute(DGConst.IX, m_relmoveto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_relmoveto.Del);
            WriteX();
            WriteY();
            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_relmoveto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_relmoveto.Y);
        }
        #endregion
    }
}
