namespace Aspose.Diagram.OpenXML
{
    class ExpForeign
    {
        private Foreign m_foreign;
        private XmlTextWriter m_writer;
        internal ExpForeign(Foreign foreign, XmlTextWriter writer)
        {
            m_foreign = foreign;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteImgOffsetX();
            WriteImgOffsetY();
            WriteImgWidth();
            WriteImgHeight();        

        }
        internal void WriteImgOffsetX()
        {
            m_writer.SaveValue(DGConst.ForeignConst.ImgOffsetX, m_foreign.ImgOffsetX);
        }
        internal void WriteImgOffsetY()
        {
            m_writer.SaveValue(DGConst.ForeignConst.ImgOffsetY, m_foreign.ImgOffsetY);
        }
        internal void WriteImgWidth()
        {
            m_writer.SaveValue(DGConst.ForeignConst.ImgWidth, m_foreign.ImgWidth);
        }
        internal void WriteImgHeight()
        {
            m_writer.SaveValue(DGConst.ForeignConst.ImgHeight, m_foreign.ImgHeight);
        }
    }
}
