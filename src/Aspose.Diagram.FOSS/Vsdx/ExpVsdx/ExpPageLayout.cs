namespace Aspose.Diagram.OpenXML
{
    class ExpPageLayout
    {
        private PageLayout m_layout;
        private XmlTextWriter m_writer;

        internal ExpPageLayout(PageLayout layout, XmlTextWriter writer)
        {
            m_layout = layout;
            m_writer = writer;

        }
        internal void Write()
        {
            WriteResizePage();
            WriteEnableGrid();
            WriteDynamicsOff();
            WriteCtrlAsInput();
            WritePlaceStyle();
            WriteRouteStyle();
            WritePlaceDepth();
            WritePlowCode();
            WriteLineJumpCode();
            WriteLineJumpStyle();
            WritePageLineJumpDirX();
            WritePageLineJumpDirY();
            WriteLineToNodeX();
            WriteLineToNodeY();
            WriteBlockSizeX();
            WriteBlockSizeY();
            WriteAvenueSizeX();
            WriteAvenueSizeY();
            WriteLineToLineX();
            WriteLineToLineY();
            WriteLineJumpFactorX();
            WriteLineJumpFactorY();
            WriteLineAdjustFrom();
            WriteLineAdjustTo();
            WriteLineRouteExt();
            WritePlaceFlip();
            WritePageShapeSplit();
        }



        internal void WriteResizePage()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.ResizePage, m_layout.ResizePage);
        }
        internal void WriteEnableGrid()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.EnableGrid, m_layout.EnableGrid);
        }
        internal void WriteDynamicsOff()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.DynamicsOff, m_layout.DynamicsOff);
        }
        internal void WriteCtrlAsInput()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.CtrlAsInput, m_layout.CtrlAsInput);
        }
        internal void WritePlaceStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceStyle, m_layout.PlaceStyle.Ufe,(int)m_layout.PlaceStyle.Value);
        }
        internal void WriteRouteStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.RouteStyle, m_layout.RouteStyle.Ufe, (int)m_layout.RouteStyle.Value);
        }
        internal void WritePlaceDepth()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceDepth, m_layout.PlaceDepth.Ufe, (int)m_layout.PlaceDepth.Value);
        }
        internal void WritePlowCode()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlowCode, m_layout.PlowCode);
        }
        internal void WriteLineJumpCode()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpCode, m_layout.LineJumpCode.Ufe, (int)m_layout.LineJumpCode.Value);
        }
        internal void WriteLineJumpStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpStyle, m_layout.LineJumpStyle.Ufe, (int)m_layout.LineJumpStyle.Value);
        }
        internal void WritePageLineJumpDirX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageLineJumpDirX, m_layout.PageLineJumpDirX.Ufe, (int)m_layout.PageLineJumpDirX.Value);
        }
        internal void WritePageLineJumpDirY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageLineJumpDirY, m_layout.PageLineJumpDirY.Ufe, (int)m_layout.PageLineJumpDirY.Value);
        }
        internal void WriteLineToNodeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToNodeX, m_layout.LineToNodeX);
        }
        internal void WriteLineToNodeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToNodeY, m_layout.LineToNodeY);
        }
        internal void WriteBlockSizeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.BlockSizeX, m_layout.BlockSizeX);
        }
        internal void WriteBlockSizeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.BlockSizeY, m_layout.BlockSizeY);
        }
        internal void WriteAvenueSizeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.AvenueSizeX, m_layout.AvenueSizeX);
        }
        internal void WriteAvenueSizeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.AvenueSizeY, m_layout.AvenueSizeY);
        }
        internal void WriteLineToLineX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToLineX, m_layout.LineToLineX);
        }
        internal void WriteLineToLineY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToLineY, m_layout.LineToLineY);
        }
        internal void WriteLineJumpFactorX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpFactorX, m_layout.LineJumpFactorX);
        }
        internal void WriteLineJumpFactorY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpFactorY, m_layout.LineJumpFactorY);
        }
        internal void WriteLineAdjustFrom()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineAdjustFrom, m_layout.LineAdjustFrom.Ufe, (int)m_layout.LineAdjustFrom.Value);
        }
        internal void WriteLineAdjustTo()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineAdjustTo, m_layout.LineAdjustTo.Ufe, (int)m_layout.LineAdjustTo.Value);
        }
        internal void WritePlaceFlip()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceFlip, m_layout.PlaceFlip.Ufe, (int)m_layout.PlaceFlip.Value);
        }
        internal void WriteLineRouteExt()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineRouteExt, m_layout.LineRouteExt.Ufe, (int)m_layout.LineRouteExt.Value);
        }
        internal void WritePageShapeSplit()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageShapeSplit, m_layout.PageShapeSplit);
        }
    }
}
