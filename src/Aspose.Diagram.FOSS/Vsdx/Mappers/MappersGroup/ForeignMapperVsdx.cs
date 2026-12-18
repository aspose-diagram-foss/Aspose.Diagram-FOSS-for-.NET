namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for ForeignMapperVsdx class (Vsdx).
	/// </summary>
    internal class ForeignMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Foreign m_Foreign;
		#endregion

		#region Public Constructors 
        public ForeignMapperVsdx(Foreign foreign, VsdxXmlHelper xmlHelper)
            : base(foreign.Node, xmlHelper)
		{
            m_Foreign = foreign;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.ForeignConst.ImgOffsetX:
                    LoadImgOffsetX();
                    break;
                case DGConst.ForeignConst.ImgOffsetY:
                    LoadImgOffsetY();
                    break;
                case DGConst.ForeignConst.ImgWidth:
                    LoadImgWidth();
                    break;
                case DGConst.ForeignConst.ImgHeight:
                    LoadImgHeight();
                    break;
            }
        }
        
        protected override void ReadAttributes()
        {
            m_Foreign.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Foreign.Del);
        }

        
		#endregion

		#region Private methods
        #region Load
        public void LoadImgOffsetX()
        {
            LoadValue(m_Foreign.ImgOffsetX);
        }
        public void LoadImgOffsetY()
        {
            LoadValue(m_Foreign.ImgOffsetY);
        }
        public void LoadImgWidth()
        {
            LoadValue(m_Foreign.ImgWidth);
        }
        public void LoadImgHeight()
        {
            LoadValue(m_Foreign.ImgHeight);
        }
        #endregion

        
        #endregion




    }
}
