namespace Aspose.Diagram.OpenXML
{
    class ExpArcTo
    {
        private ArcTo m_arcto;
        private XmlTextWriter m_writer;
        internal ExpArcTo(ArcTo arcto, XmlTextWriter writer)
        {
            m_arcto = arcto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.ArcTo);
            m_writer.WriteAttribute(DGConst.IX, m_arcto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_arcto.Del);
            WriteX();
            WriteY();
            WriteA();
            m_writer.WriteEndElement();
        }


        #region WriteArcTo
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_arcto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_arcto.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_arcto.A);
        }
        #endregion
    }
}
