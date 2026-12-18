namespace Aspose.Diagram.OpenXML
{
    class ExpRelQuadBezTo
    {
        private RelQuadBezTo m_bezto;
        private XmlTextWriter m_writer;
        internal ExpRelQuadBezTo(RelQuadBezTo bezto, XmlTextWriter writer)
        {
            m_bezto = bezto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.RelQuadBezTo);
            m_writer.WriteAttribute(DGConst.IX, m_bezto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_bezto.Del);
            WriteX();
            WriteY();
            WriteA();
            WriteB();
 
            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_bezto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_bezto.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_bezto.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_bezto.B);
        }

        #endregion
    }
}
