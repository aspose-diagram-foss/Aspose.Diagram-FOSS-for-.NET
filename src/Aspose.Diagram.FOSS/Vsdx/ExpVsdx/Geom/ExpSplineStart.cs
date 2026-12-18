namespace Aspose.Diagram.OpenXML
{
    class ExpSplineStart
    {
        private SplineStart m_splinestart;
        private XmlTextWriter m_writer;
        internal ExpSplineStart(SplineStart splinestart, XmlTextWriter writer)
        {
            m_splinestart = splinestart;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.SplineStart);
            m_writer.WriteAttribute(DGConst.IX, m_splinestart.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_splinestart.Del);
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
            m_writer.SaveValue(DGConst.GeomConst.X, m_splinestart.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_splinestart.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_splinestart.A);
        }
        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.GeomConst.B, m_splinestart.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.GeomConst.C, m_splinestart.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.GeomConst.D, m_splinestart.D);
        }
        #endregion
    }
}
