using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for VariationStyleScheme class (Vsdx).
    /// </summary>
    internal class VariationStyleSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private VariationStyleScheme m_VariationStyleScheme;
        #endregion

        #region Public Constructors
        public VariationStyleSchemeMapperVsdx(VariationStyleScheme variationStyleScheme, VsdxXmlHelper xmlHelper)
            : base(variationStyleScheme.Node, xmlHelper)
        {
            m_VariationStyleScheme = variationStyleScheme;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_VariationStyleScheme.Embellishment =
                XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Embellishment, m_VariationStyleScheme.Embellishment);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.VarStyle)
                {
                    LoadVarStyle();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadVarStyle()
        {
            VarStyle style = new VarStyle(Node);
            new VarStyleMapperVsdx(style, XmlHelperR).Load();
            style.IX = m_VariationStyleScheme.VarStyles.Add(style);
        }


        #endregion Load 
    }
}