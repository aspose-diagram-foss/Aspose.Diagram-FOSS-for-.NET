namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for PageProps class (Vsdx).
	/// </summary>
    internal class PagePropsMapperVsdx : VsdxMapper
	{

		#region Private fields
        private PageProps m_PageProps;
		#endregion

		#region Public Constructors 
        public PagePropsMapperVsdx(PageProps pageprops, VsdxXmlHelper xmlHelper)
            : base(pageprops.Node, xmlHelper)
		{
            m_PageProps = pageprops;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.PagePropsConst.PageWidth:
                    LoadPageWidth();
                    break;
                case DGConst.PagePropsConst.PageHeight:
                    LoadPageHeight();
                    break;
                case DGConst.PagePropsConst.ShdwOffsetX:
                    LoadShdwOffsetX();
                    break;
                case DGConst.PagePropsConst.ShdwOffsetY:
                    LoadShdwOffsetY();
                    break;
                case DGConst.PagePropsConst.PageScale:
                    LoadPageScale();
                    break;
                case DGConst.PagePropsConst.DrawingScale:
                    LoadDrawingScale();
                    break;
                case DGConst.PagePropsConst.DrawingSizeType:
                    LoadDrawingSizeType();
                    break;
                case DGConst.PagePropsConst.DrawingScaleType:
                    LoadDrawingScaleType();
                    break;
                case DGConst.PagePropsConst.InhibitSnap:
                    LoadInhibitSnap();
                    break;
                case DGConst.PagePropsConst.UIVisibility:
                    LoadUIVisibility();
                    break;
                case DGConst.PagePropsConst.ShdwType:
                    LoadShdwType();
                    break;
                case DGConst.PagePropsConst.ShdwObliqueAngle:
                    LoadShdwObliqueAngle();
                    break;
                case DGConst.PagePropsConst.ShdwScaleFactor:
                    LoadShdwScaleFactor();
                    break;
                case DGConst.PagePropsConst.DrawingResizeType:
                    LoadDrawingResizeType();
                    break;
            }
        }
        

		#endregion

		#region Private methods

        #region Load
        public void LoadPageWidth()
        {
            LoadValue(m_PageProps.PageWidth);
        }
        public void LoadPageHeight()
        {
            LoadValue(m_PageProps.PageHeight);
        }
        public void LoadShdwOffsetX()
        {
            LoadValue(m_PageProps.ShdwOffsetX);
        }
        public void LoadShdwOffsetY()
        {
            LoadValue(m_PageProps.ShdwOffsetY);
        }
        public void LoadPageScale()
        {
            LoadValue(m_PageProps.PageScale);
        }
        public void LoadDrawingScale()
        {
            LoadValue(m_PageProps.DrawingScale);
        }
        public void LoadDrawingSizeType()
        {
            LoadValue(m_PageProps.DrawingSizeType.Ufe);
            m_PageProps.DrawingSizeType.Value =
                (DrawingSizeTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadDrawingScaleType()
        {
            LoadValue(m_PageProps.DrawingScaleType.Ufe);
            m_PageProps.DrawingScaleType.Value
                = (DrawingScaleTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadInhibitSnap()
        {
            LoadValue(m_PageProps.InhibitSnap);
        }
        public void LoadUIVisibility()
        {
            LoadValue(m_PageProps.UIVisibility.Ufe);
            m_PageProps.UIVisibility.Value =
           (UIVisibilityValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadShdwType()
        {
            LoadValue(m_PageProps.ShdwType.Ufe);
            m_PageProps.ShdwType.Value =
                (ShdwTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadShdwObliqueAngle()
        {
            LoadValue(m_PageProps.ShdwObliqueAngle);
        }
        public void LoadShdwScaleFactor()
        {
            LoadValue(m_PageProps.ShdwScaleFactor);
        }

        public void LoadDrawingResizeType()
        {
            LoadValue(m_PageProps.DrawingResizeType.Ufe);
            m_PageProps.DrawingResizeType.Value =
                (DrawingResizeTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        #endregion
        

        #endregion




    }
}
