namespace Aspose.Diagram.OpenXML
{
    class ExpNURBSTo
    {
        private NURBSTo m_nurbsto;
        private XmlTextWriter m_writer;
        internal ExpNURBSTo(NURBSTo nurbsto, XmlTextWriter writer)
        {
            m_nurbsto = nurbsto;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.NURBSTo);
            m_writer.WriteAttribute(DGConst.IX, m_nurbsto.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_nurbsto.Del);
            WriteX();
            WriteY();
            WriteA();
            WriteB();
            WriteC();
            WriteD();
            WriteE();

            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_nurbsto.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_nurbsto.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_nurbsto.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_nurbsto.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.GeomConst.C, m_nurbsto.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.GeomConst.D, m_nurbsto.D);
        }
        internal void WriteE()
        {
            m_writer.SaveValue(DGConst.GeomConst.E, m_nurbsto.E);
        }
        #endregion
    }
}
