namespace Aspose.Diagram.OpenXML
{
    class ExpPrintProps
    {
        private PrintProps m_PrintProps;
        private XmlTextWriter m_writer;

        internal ExpPrintProps(PrintProps PrintProps, XmlTextWriter writer)
        {
            m_PrintProps = PrintProps;
            m_writer = writer;

        }
        internal void Write()
        {
            WritePageLeftMargin();
            WritePageRightMargin();
            WritePageTopMargin();
            WritePageBottomMargin();
            WriteScaleX();
            WriteScaleY();
            WritePagesX();
            WritePagesY();
            WriteCenterX();
            WriteCenterY();
            WriteOnPage();
            WritePrintGrid();
            WritPrintPageOrientation();
            WritePaperKind();
            WritePaperSource();
        }

        internal void WritePageLeftMargin()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PageLeftMargin, m_PrintProps.PageLeftMargin);
        }

        internal void WritePageRightMargin()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PageRightMargin, m_PrintProps.PageRightMargin);
        }

        internal void WritePageTopMargin()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PageTopMargin, m_PrintProps.PageTopMargin);
        }

        internal void WritePageBottomMargin()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PageBottomMargin, m_PrintProps.PageBottomMargin);
        }

        internal void WriteScaleX()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.ScaleX, m_PrintProps.ScaleX);
        }
        internal void WriteScaleY()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.ScaleY, m_PrintProps.ScaleY);
        }
        internal void WritePagesX()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PagesX, m_PrintProps.PagesX);
        }
        internal void WritePagesY()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PagesY, m_PrintProps.PagesY);
        }
        internal void WriteCenterX()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.CenterX, m_PrintProps.CenterX);
        }
        internal void WriteCenterY()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.CenterY, m_PrintProps.CenterY);
        }
        internal void WriteOnPage()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.OnPage, m_PrintProps.OnPage);
        }
        internal void WritePrintGrid()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PrintGrid, m_PrintProps.PrintGrid);
        }
        internal void WritPrintPageOrientation()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PrintPageOrientation, m_PrintProps.PrintPageOrientation.Ufe,(int)m_PrintProps.PrintPageOrientation.Value);
        }
        internal void WritePaperKind()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PaperKind, m_PrintProps.PaperKind);
        }
        internal void WritePaperSource()
        {
            m_writer.SaveValue(DGConst.PrintPropsConst.PaperSource, m_PrintProps.PaperSource);
        }
    }
}
