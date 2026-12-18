namespace Aspose.Diagram.OpenXML
{
    class ExpRelCubBezTo
    {
        private RelCubBezTo m_cubbezto;
        private XmlTextWriter m_writer;
        internal ExpRelCubBezTo(RelCubBezTo cubbezto, XmlTextWriter writer)
        {
            m_cubbezto = cubbezto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.RelCubBezTo);
            m_writer.WriteAttribute(DGConst.IX, m_cubbezto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_cubbezto.Del);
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
            m_writer.SaveValue(DGConst.GeomConst.X, m_cubbezto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_cubbezto.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_cubbezto.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_cubbezto.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.GeomConst.C, m_cubbezto.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.GeomConst.D, m_cubbezto.D);
        }
        #endregion
    }
}
