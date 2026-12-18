using Aspose.Diagram.Themes;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class LinMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Lin m_Lin;
        #endregion

        #region Public Constructors
        public LinMapperVsdx(Lin lin, VsdxXmlHelper xmlHelper)
            : base(lin.Node, xmlHelper)
        {
            m_Lin = lin;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_Lin.Ang = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Ang, 0);
            m_Lin.Scaled = XmlHelperR.ReadAttributeBool(VsdxConst.Themes.Scaled, BOOL.False);
        }

        #endregion

    }
}