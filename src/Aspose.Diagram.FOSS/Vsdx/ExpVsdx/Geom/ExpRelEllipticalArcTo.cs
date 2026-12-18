namespace Aspose.Diagram.OpenXML
{
    class ExpRelEllipticalArcTo
    {
        private RelEllipticalArcTo m_arcto;
        private XmlTextWriter m_writer;
        internal ExpRelEllipticalArcTo(RelEllipticalArcTo arcto, XmlTextWriter writer)
        {
            m_arcto = arcto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.RelEllipticalArcTo);
            m_writer.WriteAttribute(DGConst.IX, m_arcto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_arcto.Del);
            WriteX();
            WriteY();
            WriteA();
            WriteB();
            WriteC();
            WriteD();
            m_writer.WriteEndElement();
        }


        #region Write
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
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_arcto.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.GeomConst.C, m_arcto.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.GeomConst.D, m_arcto.D);
        }
        #endregion
    }
}
