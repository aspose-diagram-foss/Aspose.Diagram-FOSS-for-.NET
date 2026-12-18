namespace Aspose.Diagram.OpenXML
{
    class ExpLineTo
    {
        private LineTo m_lineto;
        private XmlTextWriter m_writer;
        internal ExpLineTo(LineTo lineto, XmlTextWriter writer)
        {
            m_lineto = lineto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.LineTo);
            m_writer.WriteAttribute(DGConst.IX,m_lineto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_lineto.Del);
            WriteX();
            WriteY();
            m_writer.WriteEndElement();
        }


        #region WriteLineTo
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_lineto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_lineto.Y);
        }

        #endregion
    }
}
