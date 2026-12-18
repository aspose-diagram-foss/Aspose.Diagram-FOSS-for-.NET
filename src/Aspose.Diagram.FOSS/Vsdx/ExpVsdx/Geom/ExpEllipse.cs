namespace Aspose.Diagram.OpenXML
{
    class ExpEllipse
    {
        private Ellipse m_ellipse;
        private XmlTextWriter m_writer;
        internal ExpEllipse(Ellipse ellipse, XmlTextWriter writer)
        {
            m_ellipse = ellipse;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.Ellipse);
            m_writer.WriteAttribute(DGConst.IX, m_ellipse.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_ellipse.Del);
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
            m_writer.SaveValue(DGConst.GeomConst.X, m_ellipse.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_ellipse.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_ellipse.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_ellipse.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.GeomConst.C, m_ellipse.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.GeomConst.D, m_ellipse.D);
        }
        #endregion
    }
}
