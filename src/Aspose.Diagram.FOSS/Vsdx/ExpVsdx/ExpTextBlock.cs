namespace Aspose.Diagram.OpenXML
{
    class ExpTextBlock
    {
        private TextBlock m_TextBlock;
        private XmlTextWriter m_writer;
        internal ExpTextBlock(TextBlock textBlock, XmlTextWriter writer)
        {
            m_TextBlock = textBlock;
            m_writer = writer;
        }
        internal void Write()
        {

            WriteLeftMargin();
            WriteRightMargin();
            WriteTopMargin();
            WriteBottomMargin();
            WriteVerticalAlign();
            WriteTextBkgnd();
            WriteDefaultTabStop();
            WriteTextDirection();
            WriteTextBkgndTrans();
        }


        #region WriteTextBlock
        internal void WriteLeftMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.LeftMargin, m_TextBlock.LeftMargin);
        }

        internal void WriteRightMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.RightMargin, m_TextBlock.RightMargin);
        }

        internal void WriteTopMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TopMargin, m_TextBlock.TopMargin);
        }

        internal void WriteBottomMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.BottomMargin, m_TextBlock.BottomMargin);
        }
        internal void WriteVerticalAlign()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.VerticalAlign, m_TextBlock.VerticalAlign.Ufe,(int)m_TextBlock.VerticalAlign.Value);
        }
        internal void WriteTextBkgnd()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextBkgnd, m_TextBlock.TextBkgnd);
        }

        internal void WriteDefaultTabStop()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.DefaultTabStop, m_TextBlock.DefaultTabStop);
        }
        internal void WriteTextDirection()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextDirection, m_TextBlock.TextDirection.Ufe, (int)m_TextBlock.TextDirection.Value);
        }
        internal void WriteTextBkgndTrans()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextBkgndTrans, m_TextBlock.TextBkgndTrans);
        }
        #endregion
    }
}
