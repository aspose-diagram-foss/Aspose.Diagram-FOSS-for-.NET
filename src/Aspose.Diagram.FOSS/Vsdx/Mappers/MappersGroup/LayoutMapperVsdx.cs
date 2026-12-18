namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Layout class (Vsdx).
	/// </summary>
    internal class LayoutMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Layout m_Layout;
		#endregion

		#region Public Constructors 
        public LayoutMapperVsdx(Layout layout, VsdxXmlHelper xmlHelper)
            : base(layout.Node, xmlHelper)
		{
            m_Layout = layout;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.LayoutConst.ShapePermeableX:
                    LoadShapePermeableX();
                    break;
                case DGConst.LayoutConst.ShapePermeableY:
                    LoadShapePermeableY();
                    break;
                case DGConst.LayoutConst.ShapePermeablePlace:
                    LoadShapePermeablePlace();
                    break;
                case DGConst.LayoutConst.ShapeFixedCode:
                    LoadShapeFixedCode();
                    break;
                case DGConst.LayoutConst.ShapePlowCode:
                    LoadShapePlowCode();
                    break;
                case DGConst.LayoutConst.ShapeRouteStyle:
                    LoadShapeRouteStyle();
                    break;
                case DGConst.LayoutConst.ConFixedCode:
                    LoadConFixedCode();
                    break;
                case DGConst.LayoutConst.ConLineJumpCode:
                    LoadConLineJumpCode();
                    break;
                case DGConst.LayoutConst.ConLineJumpStyle:
                    LoadConLineJumpStyle();
                    break;
                case DGConst.LayoutConst.ConLineJumpDirX:
                    LoadConLineJumpDirX();
                    break;
                case DGConst.LayoutConst.ConLineJumpDirY:
                    LoadConLineJumpDirY();
                    break;
                case DGConst.LayoutConst.ShapePlaceFlip:
                    LoadShapePlaceFlip();
                    break;
                case DGConst.LayoutConst.ConLineRouteExt:
                    LoadConLineRouteExt();
                    break;
                case DGConst.LayoutConst.ShapeSplit:
                    LoadShapeSplit();
                    break;
                case DGConst.LayoutConst.ShapeSplittable:
                    LoadShapeSplittable();
                    break;
                case DGConst.LayoutConst.ShapePlaceStyle:
                    LoadShapePlaceStyle();
                    break;
                case DGConst.LayoutConst.Relationships:
                    LoadRelationships();
                    break;
                case DGConst.LayoutConst.DisplayLevel:
                    LoadDisplayLevel();
                    break;
            }
        }
        

       

		#endregion

		#region Private methods

        #region Load
        public void LoadShapePermeableX()
        {
            LoadValue(m_Layout.ShapePermeableX);
        }

        public void LoadShapePermeableY()
        {
            LoadValue(m_Layout.ShapePermeableY);
        }

        public void LoadShapePermeablePlace()
        {
            LoadValue(m_Layout.ShapePermeablePlace);
        }

        public void LoadShapeFixedCode()
        {
            LoadValue(m_Layout.ShapeFixedCode.Ufe);
            m_Layout.ShapeFixedCode.Value =
                (ShapeFixedCodeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadShapePlowCode()
        {
            LoadValue(m_Layout.ShapePlowCode.Ufe);
            m_Layout.ShapePlowCode.Value =
                (ShapePlowCodeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadShapeRouteStyle()
        {
            LoadValue(m_Layout.ShapeRouteStyle.Ufe);
            m_Layout.ShapeRouteStyle.Value =
                (ShapeRouteStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConFixedCode()
        {
            LoadValue(m_Layout.ConFixedCode.Ufe);
            m_Layout.ConFixedCode.Value =
                (ConFixedCodeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConLineJumpCode()
        {
            LoadValue(m_Layout.ConLineJumpCode.Ufe);
            m_Layout.ConLineJumpCode.Value =
                (ConLineJumpCodeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConLineJumpStyle()
        {
            LoadValue(m_Layout.ConLineJumpStyle.Ufe);
            m_Layout.ConLineJumpStyle.Value =
                (ConLineJumpStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConLineJumpDirX()
        {
            LoadValue(m_Layout.ConLineJumpDirX.Ufe);
            m_Layout.ConLineJumpDirX.Value =
                (ConLineJumpDirXValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConLineJumpDirY()
        {
            LoadValue(m_Layout.ConLineJumpDirY.Ufe);
            m_Layout.ConLineJumpDirY.Value =
                (ConLineJumpDirYValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadShapePlaceFlip()
        {
            LoadValue(m_Layout.ShapePlaceFlip.Ufe);
            m_Layout.ShapePlaceFlip.Value =
                (ShapePlaceFlipValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadConLineRouteExt()
        {
            LoadValue(m_Layout.ConLineRouteExt.Ufe);
            m_Layout.ConLineRouteExt.Value =
                (ConLineRouteExtValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadShapeSplit()
        {
            LoadValue(m_Layout.ShapeSplit);
        }

        public void LoadShapeSplittable()
        {
            LoadValue(m_Layout.ShapeSplittable);
        }


        public void LoadShapePlaceStyle()
        {
            LoadValue(m_Layout.ShapePlaceStyle.Ufe);
            m_Layout.ShapePlaceStyle.Value =
                (ShapePlaceStyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }
        public void LoadRelationships()
        {
            LoadValue(m_Layout.Relationships);
        }

        public void LoadDisplayLevel()
        {
            LoadValue(m_Layout.DisplayLevel);
        }

        #endregion

        

        #endregion




    }
}
