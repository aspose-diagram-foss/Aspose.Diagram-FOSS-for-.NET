namespace Aspose.Diagram.OpenXML
{
    class ExpGradientFill
    {
        private GradientFill m_fill;
        private XmlTextWriter m_writer;
        internal ExpGradientFill(GradientFill fill, XmlTextWriter writer)
        {
            m_fill = fill;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.SaveValue(DGConst.FillConst.FillGradientDir, m_fill.GradientDir);
            m_writer.SaveValue(DGConst.FillConst.FillGradientAngle, m_fill.GradientAngle);
            m_writer.SaveValue(DGConst.FillConst.FillGradientEnabled, m_fill.GradientEnabled);
            WriteFillGradient();
            
        }


        #region Write
        internal void WriteFillGradient()
        {
            if (m_fill.GradientStops.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.FillConst.FillGradient);
            foreach (GradientStop stop in m_fill.GradientStops)
            {

                WriteGradientStop(stop);
                
            }
            m_writer.WriteEndElement();
        }
        internal void WriteGradientStop(GradientStop stop)
        {
            new ExpGradientStop(stop, m_writer).Write();
        }
       
        #endregion
    }
}
