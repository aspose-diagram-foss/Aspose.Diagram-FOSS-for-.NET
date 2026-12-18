namespace Aspose.Diagram.OpenXML
{
    class ExpLineGradient
    {
        private GradientFill m_fill;
        private XmlTextWriter m_writer;
        internal ExpLineGradient(GradientFill fill, XmlTextWriter writer)
        {
            m_fill = fill;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.SaveValue(DGConst.LineConst.LineGradientDir, m_fill.GradientDir);
            m_writer.SaveValue(DGConst.LineConst.LineGradientAngle, m_fill.GradientAngle);
            m_writer.SaveValue(DGConst.LineConst.LineGradientEnabled, m_fill.GradientEnabled);
            WriteLineGradient();

        }


        #region WriteLineGradient
        internal void WriteLineGradient()
        {
            if (m_fill.GradientStops.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.LineConst.LineGradient);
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
