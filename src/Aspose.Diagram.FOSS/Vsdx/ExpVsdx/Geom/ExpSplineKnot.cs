namespace Aspose.Diagram.OpenXML
{
    class ExpSplineKnot
    {
        private SplineKnot m_splineknot;
        private XmlTextWriter m_writer;
        internal ExpSplineKnot(SplineKnot splineknot, XmlTextWriter writer)
        {
            m_splineknot = splineknot;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.T, DGConst.GeomConst.SplineKnot);
            m_writer.WriteAttribute(DGConst.IX, m_splineknot.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_splineknot.Del);
            WriteX();
            WriteY();
            WriteA();

            m_writer.WriteEndElement();
        }


        #region Write
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.GeomConst.X, m_splineknot.X);
        }

        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.GeomConst.Y, m_splineknot.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.GeomConst.A, m_splineknot.A);
        }

        #endregion
    }
}
