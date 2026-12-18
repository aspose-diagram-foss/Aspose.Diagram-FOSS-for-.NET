namespace Aspose.Diagram.OpenXML
{
    class ExpRelLineTo
    {
        private RelLineTo m_rellineto;
        private XmlTextWriter m_writer;
        internal ExpRelLineTo(RelLineTo rellineto, XmlTextWriter writer)
        {
            m_rellineto = rellineto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.RelLineTo);
            m_writer.WriteAttribute(DGConst.IX, m_rellineto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_rellineto.Del);
            WriteX();
            WriteY();
            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_rellineto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_rellineto.Y);
        }
        #endregion
    }
}
