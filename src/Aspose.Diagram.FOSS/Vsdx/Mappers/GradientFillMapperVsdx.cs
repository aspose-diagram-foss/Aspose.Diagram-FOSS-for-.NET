namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for GradientFillMapperVsdx class (Vsdx).
    /// </summary>
    internal class GradientFillMapperVsdx : VsdxMapper
    {

        #region Private fields

        private Fill m_fill;
        private GradientFill m_GradFill;
        #endregion

        #region Public Constructors
        public GradientFillMapperVsdx(Fill fill, VsdxXmlHelper xmlHelper)
            : base(fill.Node, xmlHelper)
        {
            m_fill = fill;
            m_GradFill = fill.GradientFill;
        }
        #endregion

        #region Protected methods

        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.FillConst.FillGradientDir:
                    LoadGradientDir();
                    break;
                case DGConst.FillConst.FillGradientAngle:
                    LoadGradientAngle();
                    break;
                case DGConst.FillConst.FillGradientEnabled:
                    LoadGradientEnabled();
                    break;
                case DGConst.FillConst.FillGradient:
                    LoadFillGradientStops();
                    break;
            }
        }
        

        #endregion

        #region Private methods

        #region Load
        public void LoadGradientDir()
        {
            LoadValue(m_GradFill.GradientDir);
        }
        public void LoadGradientAngle()
        {
            LoadValue(m_GradFill.GradientAngle);
        }
        public void LoadGradientEnabled()
        {
            LoadValue(m_GradFill.GradientEnabled);
        }
        public void LoadFillGradientStops()
        {
            m_fill.FillType = FillType.Gradient;
            new GradientStopsMapperVsdx(m_GradFill.Node, m_GradFill.GradientStops, XmlHelperR).Load();
        }
       
        #endregion


        #endregion




    }
}
