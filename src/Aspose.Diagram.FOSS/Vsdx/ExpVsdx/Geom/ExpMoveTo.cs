namespace Aspose.Diagram.OpenXML
{
    class ExpMoveTo
    {
        private MoveTo m_moveto;
        private XmlTextWriter m_writer;
        internal ExpMoveTo(MoveTo moveto, XmlTextWriter writer)
        {
            m_moveto = moveto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.MoveTo);
            m_writer.WriteAttribute(DGConst.IX, m_moveto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_moveto.Del);
            WriteX();
            WriteY();
            m_writer.WriteEndElement();
        }


        #region WriteMoveTo
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_moveto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_moveto.Y);
        }
        #endregion
    }
}
