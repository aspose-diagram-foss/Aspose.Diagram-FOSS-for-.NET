namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for GradientLineMapperVsdx class (Vsdx).
    /// </summary>
    internal class GradientLineMapperVsdx : VsdxMapper
    {

        #region Private fields

        private Line m_Line;
        private GradientFill m_GradFill;

        #endregion

        #region Public Constructors
        public GradientLineMapperVsdx(Line line, VsdxXmlHelper xmlHelper)
            : base(line.Node, xmlHelper)
        {
            m_Line = line;
            m_GradFill = line.GradientLine;
        }
        #endregion

        #region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.LineConst.LineGradientDir:
                    LoadGradientDir();
                    break;
                case DGConst.LineConst.LineGradientAngle:
                    LoadGradientAngle();
                    break;
                case DGConst.LineConst.LineGradientEnabled:
                    LoadGradientEnabled();
                    break;
                case DGConst.LineConst.LineGradient:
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
            m_Line.FillType = FillType.Gradient;
            new GradientStopsMapperVsdx(m_GradFill.Node, m_GradFill.GradientStops, XmlHelperR).Load();
        }

        #endregion


        #endregion




    }
}
