namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for FillMapperXML class (Vsdx).
	/// </summary>
    internal class FillMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Fill m_Fill;

		#endregion

		#region Public Constructors 
        public FillMapperVsdx(Fill fill, VsdxXmlHelper xmlHelper)
            : base(fill.Node, xmlHelper)
		{
            m_Fill = fill;

		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.FillConst.FillForegnd:
                    LoadFillForegnd();
                    break;
                case DGConst.FillConst.FillBkgnd:
                    LoadFillBkgnd();
                    break;
                case DGConst.FillConst.FillPattern:
                    LoadFillPattern();
                    break;
                case DGConst.FillConst.ShdwForegnd:
                    LoadShdwForegnd();
                    break;
                case DGConst.FillConst.ShdwBkgnd:
                    LoadShdwBkgnd();
                    break;
                case DGConst.FillConst.ShdwPattern:
                    LoadShdwPattern();
                    break;
                case DGConst.FillConst.FillForegndTrans:
                    LoadFillForegndTrans();
                    break;
                case DGConst.FillConst.FillBkgndTrans:
                    LoadFillBkgndTrans();
                    break;
                case DGConst.FillConst.ShdwForegndTrans:
                    LoadShdwForegndTrans();
                    break;
                case DGConst.FillConst.ShdwBkgndTrans:
                    LoadShdwBkgndTrans();
                    break;
                case DGConst.FillConst.ShapeShdwType:
                    LoadShapeShdwType();
                    break;
                case DGConst.FillConst.ShapeShdwShow:
                    LoadShapeShdwShow();
                    break;
                case DGConst.FillConst.ShapeShdwOffsetX:
                    LoadShapeShdwOffsetX();
                    break;
                case DGConst.FillConst.ShapeShdwOffsetY:
                    LoadShapeShdwOffsetY();
                    break;
                case DGConst.FillConst.ShapeShdwObliqueAngle:
                    LoadShapeShdwObliqueAngle();
                    break;
                case DGConst.FillConst.ShapeShdwScaleFactor:
                    LoadShapeShdwScaleFactor();
                    break;
                case DGConst.FillConst.ShapeShdwBlur:
                    LoadShapeShdwBlur();
                    break;
            }
        }
        

        
		#endregion

		#region Private methods

        #region Load
        public void LoadFillForegnd()
        {
            LoadValue(m_Fill.FillForegnd);
        }
        public void LoadFillBkgnd()
        {
            LoadValue(m_Fill.FillBkgnd);
        }
        public void LoadFillPattern()
        {
            LoadValue(m_Fill.FillPattern);
        }
        public void LoadShdwForegnd()
        {
            LoadValue(m_Fill.ShdwForegnd);
        }
        public void LoadShdwBkgnd()
        {
            LoadValue(m_Fill.ShdwBkgnd);
        }
        public void LoadShdwPattern()
        {
            LoadValue(m_Fill.ShdwPattern);
        }
        public void LoadFillForegndTrans()
        {
            LoadValue(m_Fill.FillForegndTrans);
        }
        public void LoadFillBkgndTrans()
        {
            LoadValue(m_Fill.FillBkgndTrans);
        }
        public void LoadShdwForegndTrans()
        {
            LoadValue(m_Fill.ShdwForegndTrans);
        }
        public void LoadShdwBkgndTrans()
        {
            LoadValue(m_Fill.ShdwBkgndTrans);
        }
        public void LoadShapeShdwType()
        {
            LoadValue(m_Fill.ShapeShdwType.Ufe);

            m_Fill.ShapeShdwType.Value =
                (ShapeShdwTypeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadShapeShdwShow()
        {
            LoadValue(m_Fill.ShapeShdwShow.Ufe);
            m_Fill.ShapeShdwShow.Value =
                (ShapeShdwShowValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        public void LoadShapeShdwOffsetX()
        {
            LoadValue(m_Fill.ShapeShdwOffsetX);
        }
        public void LoadShapeShdwOffsetY()
        {
            LoadValue(m_Fill.ShapeShdwOffsetY);
        }
        public void LoadShapeShdwObliqueAngle()
        {
            LoadValue(m_Fill.ShapeShdwObliqueAngle);
        }
        public void LoadShapeShdwScaleFactor()
        {
            LoadValue(m_Fill.ShapeShdwScaleFactor);
        }
        public void LoadShapeShdwBlur()
        {
            LoadValue(m_Fill.ShapeShdwBlur);
        }
        #endregion

        

        #endregion




    }
}
