namespace Aspose.Diagram.OpenXML
{
    class ExpAlign
    {
        private Align m_Align;
        private XmlTextWriter m_writer;
        internal ExpAlign(Align Align, XmlTextWriter writer)
        {
            m_Align = Align;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteAlignLeft();
            WriteAlignCenter();
            WriteAlignRight();
            WriteAlignTop();
            WriteAlignMiddle();
            WriteAlignBottom();

        }


        #region WriteAlign
        internal void WriteAlignLeft()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignLeft, m_Align.AlignLeft);
        }

        internal void WriteAlignCenter()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignCenter, m_Align.AlignCenter);
        }
        internal void WriteAlignRight()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignRight, m_Align.AlignRight);
        }

        internal void WriteAlignTop()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignTop, m_Align.AlignTop);
        }
        internal void WriteAlignMiddle()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignMiddle, m_Align.AlignMiddle);
        }
        internal void WriteAlignBottom()
        {
            m_writer.SaveValue(DGConst.AlignConst.AlignBottom, m_Align.AlignBottom);
        }

        #endregion
    }
}
