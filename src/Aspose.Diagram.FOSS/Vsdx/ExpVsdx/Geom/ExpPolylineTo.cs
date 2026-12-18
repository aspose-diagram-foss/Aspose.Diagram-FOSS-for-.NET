namespace Aspose.Diagram.OpenXML
{
    class ExpPolylineTo
    {
        private PolylineTo m_polylineTo;
        private XmlTextWriter m_writer;
        internal ExpPolylineTo(PolylineTo polylineTo, XmlTextWriter writer)
        {
            m_polylineTo = polylineTo;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.PolylineTo);
            m_writer.WriteAttribute(DGConst.IX, m_polylineTo.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_polylineTo.Del);
            WriteX();
            WriteY();
            WriteA();
            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_polylineTo.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_polylineTo.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_polylineTo.A);
        }
        #endregion
    }
}
