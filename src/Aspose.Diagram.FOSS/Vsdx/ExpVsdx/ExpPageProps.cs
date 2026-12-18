namespace Aspose.Diagram.OpenXML
{
    class ExpPageProps
    {
        private PageProps m_pageProps;
        private XmlTextWriter m_writer;
        internal ExpPageProps(PageProps ps, XmlTextWriter writer)
        {
            m_pageProps = ps;
            m_writer = writer;
        }
        internal void Write()
        {
            WritePageWidth();
            WritePageHeight();
            WriteShdwOffsetX();
            WriteShdwOffsetY();
            WritePageScale();
            WriteDrawingScale();
            WriteDrawingSizeType();
            WriteDrawingResizeType();
            WriteDrawingScaleType();
            WritShdwType();
            WriteInhibitSnap();
            WriteUIVisibility();
            WriteShdwObliqueAngle();
            WriteShdwScaleFactor();
        }
        private void WritePageWidth()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.PageWidth, m_pageProps.PageWidth);
        }
        private void WritePageHeight()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.PageHeight, m_pageProps.PageHeight);
        }
        private void WriteShdwOffsetX()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.ShdwOffsetX, m_pageProps.ShdwOffsetX);
        }
        private void WriteShdwOffsetY()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.ShdwOffsetY, m_pageProps.ShdwOffsetY);
        }
        private void WritePageScale()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.PageScale, m_pageProps.PageScale);
        }
        private void WriteDrawingScale()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.DrawingScale, m_pageProps.DrawingScale);
        }
        private void WriteDrawingSizeType()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.DrawingSizeType, m_pageProps.DrawingSizeType.Ufe, (int)m_pageProps.DrawingSizeType.Value);
        }
        private void WriteDrawingResizeType()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.DrawingResizeType, m_pageProps.DrawingResizeType.Ufe, (int)m_pageProps.DrawingResizeType.Value);
        }
        private void WriteDrawingScaleType()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.DrawingScaleType, m_pageProps.DrawingScaleType.Ufe, (int)m_pageProps.DrawingScaleType.Value);
        }
        private void WritShdwType()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.ShdwType, m_pageProps.ShdwType.Ufe, (int)m_pageProps.ShdwType.Value);
        }
        private void WriteInhibitSnap()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.InhibitSnap, m_pageProps.InhibitSnap);
        }
        private void WriteUIVisibility()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.UIVisibility, m_pageProps.UIVisibility.Ufe,(int)m_pageProps.UIVisibility.Value);
        }
        private void WriteShdwObliqueAngle()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.ShdwObliqueAngle, m_pageProps.ShdwObliqueAngle);
        }
        private void WriteShdwScaleFactor()
        {
            m_writer.SaveValue(DGConst.PagePropsConst.ShdwScaleFactor, m_pageProps.ShdwScaleFactor);
        }
    }
}
