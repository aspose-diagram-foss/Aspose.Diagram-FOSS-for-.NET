using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FillPropsMapperVsdx class (Vsdx).
    /// </summary>
    internal class FillPropsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FillProps m_FillProps;
        #endregion

        #region Public Constructors
        public FillPropsMapperVsdx(FillProps fillProps, VsdxXmlHelper xmlHelper)
            : base(fillProps.Node, xmlHelper)
        {
            m_FillProps = fillProps;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_FillProps.Pattern = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Pattern,
                m_FillProps.Pattern);
        }

        #endregion



    }
}