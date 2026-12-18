namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for StyleProp class (Vsdx).
	/// </summary>
    internal class StylePropMapperVsdx : VsdxMapper
	{

		#region Private fields
        private StyleProp m_StyleProp;
		#endregion

		#region Public Constructors 
        public StylePropMapperVsdx(StyleProp styleprop, VsdxXmlHelper xmlHelper)
            : base(styleprop.Node, xmlHelper)
		{
            m_StyleProp = styleprop;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.StylePropConst.EnableLineProps:
                    LoadEnableLineProps();
                    break;
                case DGConst.StylePropConst.EnableFillProps:
                    LoadEnableFillProps();
                    break;
                case DGConst.StylePropConst.EnableTextProps:
                    LoadEnableTextProps();
                    break;
                case DGConst.StylePropConst.HideForApply:
                    LoadHideForApply();
                    break;
            }
        }
        

		#endregion

		#region Private methods

        #region Load

        public void LoadEnableLineProps()
        {
            LoadValue(m_StyleProp.EnableLineProps);
        }
        public void LoadEnableFillProps()
        {
            LoadValue(m_StyleProp.EnableFillProps);
        }
        public void LoadEnableTextProps()
        {
            LoadValue(m_StyleProp.EnableTextProps);
        }
        public void LoadHideForApply()
        {
            LoadValue(m_StyleProp.HideForApply);
        }
        #endregion Load

        

        #endregion




    }
}
