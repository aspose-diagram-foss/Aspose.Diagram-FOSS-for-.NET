namespace Aspose.Diagram.OpenXML
{
    class ExpLine
    {
        private Line m_line;
        private XmlTextWriter m_writer;
        internal ExpLine(Line line, XmlTextWriter writer)
        {
            m_line = line;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteLineWeight();
            WriteCompoundType();
            WriteLineColor();
            WriteLinePattern();
            WriteLineRounding();
            WriteEndArrowSize();
            WriteBeginArrow();
            WriteEndArrow();
            WriteLineCap();
            WriteBeginArrowSize();
            WriteLineColorTrans();
        }
        #region WriteLine
        internal void WriteLineWeight()
        {
            m_writer.SaveValue(DGConst.LineConst.LineWeight, m_line.LineWeight);

        }
        internal void WriteCompoundType()
        {
            m_writer.SaveValue(DGConst.LineConst.CompoundType, m_line.CompoundType.Ufe,(int)m_line.CompoundType.Value);

        }
        internal void WriteLineColor()
        {
            m_writer.SaveValue(DGConst.LineConst.LineColor, m_line.LineColor);

        }

        internal void WriteLinePattern()
        {
            m_writer.SaveValue(DGConst.LineConst.LinePattern, m_line.LinePattern);
        }

        internal void WriteLineRounding()
        {
            m_writer.SaveValue(DGConst.LineConst.Rounding, m_line.Rounding);

        }

        internal void WriteEndArrowSize()
        {
            m_writer.SaveValue(DGConst.LineConst.EndArrowSize, m_line.EndArrowSize);
        }

        internal void WriteBeginArrow()
        {
            m_writer.SaveValue(DGConst.LineConst.BeginArrow, m_line.BeginArrow);
        }

        internal void WriteEndArrow()
        {
            m_writer.SaveValue(DGConst.LineConst.EndArrow, m_line.EndArrow);
        }

        internal void WriteLineCap()
        {
            m_writer.SaveValue(DGConst.LineConst.LineCap, m_line.LineCap);
        }

        internal void WriteBeginArrowSize()
        {
            m_writer.SaveValue(DGConst.LineConst.BeginArrowSize, m_line.BeginArrowSize);

        }

        internal void WriteLineColorTrans()
        {
            m_writer.SaveValue(DGConst.LineConst.LineColorTrans, m_line.LineColorTrans);

        }
        #endregion
    }
}
