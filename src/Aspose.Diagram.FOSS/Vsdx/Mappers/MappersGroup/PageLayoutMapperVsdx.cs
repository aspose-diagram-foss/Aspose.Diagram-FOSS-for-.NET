namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for PageLayout class (Vsdx).
	/// </summary>
    internal class PageLayoutMapperVsdx : VsdxMapper
	{

		#region Private fields
        private PageLayout m_PageLayout;
		#endregion

		#region Public Constructors 
        public PageLayoutMapperVsdx(PageLayout pageLayout, VsdxXmlHelper xmlHelper)
            : base(pageLayout.Node, xmlHelper)
		{
            m_PageLayout = pageLayout;
		}
		#endregion

		#region Protected methods

        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.PageLayoutConst.ResizePage:
                    LoadResizePage();
                    break;
                case DGConst.PageLayoutConst.EnableGrid:
                    LoadEnableGrid();
                    break;
                case DGConst.PageLayoutConst.DynamicsOff:
                    LoadDynamicsOff();
                    break;
                case DGConst.PageLayoutConst.CtrlAsInput:
                    LoadCtrlAsInput();
                    break;
                case DGConst.PageLayoutConst.PlaceStyle:
                    LoadPlaceStyle();
                    break;
                case DGConst.PageLayoutConst.RouteStyle:
                    LoadRouteStyle();
                    break;
                case DGConst.PageLayoutConst.PlaceDepth:
                    LoadPlaceDepth();
                    break;
                case DGConst.PageLayoutConst.PlowCode:
                    LoadPlowCode();
                    break;
                case DGConst.PageLayoutConst.LineJumpCode:
                    LoadLineJumpCode();
                    break;
                case DGConst.PageLayoutConst.LineJumpStyle:
                    LoadLineJumpStyle();
                    break;
                case DGConst.PageLayoutConst.PageLineJumpDirX:
                    LoadPageLineJumpDirX();
                    break;
                case DGConst.PageLayoutConst.PageLineJumpDirY:
                    LoadPageLineJumpDirY();
                    break;
                case DGConst.PageLayoutConst.LineToNodeX:
                    LoadLineToNodeX();
                    break;
                case DGConst.PageLayoutConst.LineToNodeY:
                    LoadLineToNodeY();
                    break;
                case DGConst.PageLayoutConst.BlockSizeX:
                    LoadBlockSizeX();
                    break;
                case DGConst.PageLayoutConst.BlockSizeY:
                    LoadBlockSizeY();
                    break;
                case DGConst.PageLayoutConst.AvenueSizeX:
                    LoadAvenueSizeX();
                    break;
                case DGConst.PageLayoutConst.AvenueSizeY:
                    LoadAvenueSizeY();
                    break;
                case DGConst.PageLayoutConst.LineToLineX:
                    LoadLineToLineX();
                    break;
                case DGConst.PageLayoutConst.LineToLineY:
                    LoadLineToLineY();
                    break;
                case DGConst.PageLayoutConst.LineJumpFactorX:
                    LoadLineJumpFactorX();
                    break;
                case DGConst.PageLayoutConst.LineJumpFactorY:
                    LoadLineJumpFactorY();
                    break;
                case DGConst.PageLayoutConst.LineAdjustFrom:
                    LoadLineAdjustFrom();
                    break;
                case DGConst.PageLayoutConst.LineAdjustTo:
                    LoadLineAdjustTo();
                    break;
                case DGConst.PageLayoutConst.PlaceFlip:
                    LoadPlaceFlip();
                    break;
                case DGConst.PageLayoutConst.LineRouteExt:
                    LoadLineRouteExt();
                    break;
                case DGConst.PageLayoutConst.PageShapeSplit:
                    LoadPageShapeSplit();
                    break;
                case DGConst.PageLayoutConst.AvoidPageBreaks:
                    LoadAvoidPageBreaks();
                    break;
            }
        }
        
		#endregion

		#region Private methods

        #region Load
        public void LoadResizePage()
        {
            LoadValue(m_PageLayout.ResizePage);
        }

        public void LoadEnableGrid()
        {
            LoadValue(m_PageLayout.EnableGrid);
        }

        public void LoadDynamicsOff()
        {
            LoadValue(m_PageLayout.DynamicsOff);
        }


        public void LoadCtrlAsInput()
        {
            LoadValue(m_PageLayout.CtrlAsInput);
        }

        public void LoadPlaceStyle()
        {
            LoadValue(m_PageLayout.PlaceStyle.Ufe);
            m_PageLayout.PlaceStyle.Value =
                (PlaceStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadRouteStyle()
        {
            LoadValue(m_PageLayout.RouteStyle.Ufe);
            m_PageLayout.RouteStyle.Value =
                (RouteStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPlaceDepth()
        {
            LoadValue(m_PageLayout.PlaceDepth.Ufe);
            m_PageLayout.PlaceDepth.Value =
                (PlaceDepthValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPlowCode()
        {
            LoadValue(m_PageLayout.PlowCode);
        }

        public void LoadLineJumpCode()
        {
            LoadValue(m_PageLayout.LineJumpCode.Ufe);
            m_PageLayout.LineJumpCode.Value =
                (LineJumpCodeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLineJumpStyle()
        {
            LoadValue(m_PageLayout.LineJumpStyle.Ufe);
            m_PageLayout.LineJumpStyle.Value =
                (LineJumpStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPageLineJumpDirX()
        {
            LoadValue(m_PageLayout.PageLineJumpDirX.Ufe);
            m_PageLayout.PageLineJumpDirX.Value =
                (PageLineJumpDirXValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPageLineJumpDirY()
        {
            LoadValue(m_PageLayout.PageLineJumpDirY.Ufe);
            m_PageLayout.PageLineJumpDirY.Value =
                (PageLineJumpDirYValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLineToNodeX()
        {
            LoadValue(m_PageLayout.LineToNodeX);
        }

        public void LoadLineToNodeY()
        {
            LoadValue(m_PageLayout.LineToNodeY);
        }

        public void LoadBlockSizeX()
        {
            LoadValue(m_PageLayout.BlockSizeX);
        }

        public void LoadBlockSizeY()
        {
            LoadValue(m_PageLayout.BlockSizeY);
        }

        public void LoadAvenueSizeX()
        {
            LoadValue(m_PageLayout.AvenueSizeX);
        }

        public void LoadAvenueSizeY()
        {
            LoadValue(m_PageLayout.AvenueSizeY);
        }

        public void LoadLineToLineX()
        {
            LoadValue(m_PageLayout.LineToLineX);
        }

        public void LoadLineToLineY()
        {
            LoadValue(m_PageLayout.LineToLineY);
        }

        public void LoadLineJumpFactorX()
        {
            LoadValue(m_PageLayout.LineJumpFactorX);
        }

        public void LoadLineJumpFactorY()
        {
            LoadValue(m_PageLayout.LineJumpFactorY);
        }

        public void LoadLineAdjustFrom()
        {
            LoadValue(m_PageLayout.LineAdjustFrom.Ufe);
            m_PageLayout.LineAdjustFrom.Value =
                (LineAdjustFromValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLineAdjustTo()
        {
            LoadValue(m_PageLayout.LineAdjustTo.Ufe);
            m_PageLayout.LineAdjustTo.Value =
                (LineAdjustToValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPlaceFlip()
        {
            LoadValue(m_PageLayout.PlaceFlip.Ufe);
            m_PageLayout.PlaceFlip.Value = (PlaceFlipValue)XmlHelperR.ReadIntValue();
            m_PageLayout.PlaceFlip.Value =
                (PlaceFlipValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLineRouteExt()
        {
            LoadValue(m_PageLayout.LineRouteExt.Ufe);
            m_PageLayout.LineRouteExt.Value =
                (LineRouteExtValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadPageShapeSplit()
        {
            LoadValue(m_PageLayout.PageShapeSplit);
        }

        public void LoadAvoidPageBreaks()
        {
            LoadValue(m_PageLayout.AvoidPageBreaks);
        }


		#endregion

        #endregion




    }
}
