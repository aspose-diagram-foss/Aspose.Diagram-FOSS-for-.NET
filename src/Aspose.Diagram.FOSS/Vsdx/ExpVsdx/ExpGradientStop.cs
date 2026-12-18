namespace Aspose.Diagram.OpenXML
{
    class ExpGradientStop
    {
        private GradientStop m_stop;
        private XmlTextWriter m_writer;
        internal ExpGradientStop(GradientStop stop, XmlTextWriter writer)
        {
            m_stop = stop;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_stop.IX);
            WriteGradientStopColor();
            WriteGradientStopColorTrans();
            WriteGradientStopPosition();
            m_writer.WriteEndElement();
        }


        #region WriteGradientStop
        internal void WriteGradientStopColor()
        {
            m_writer.SaveValue(DGConst.GradientStopConst.GradientStopColor, m_stop.Color);
        }
        internal void WriteGradientStopColorTrans()
        {
            m_writer.SaveValue(DGConst.GradientStopConst.GradientStopColorTrans, m_stop.Transparency);
        }
        internal void WriteGradientStopPosition()
        {
            m_writer.SaveValue(DGConst.GradientStopConst.GradientStopPosition, m_stop.Position);
        }
        #endregion
    }
}
