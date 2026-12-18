using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for VariationStyleSchemeLst class (Vsdx).
    /// </summary>
    internal class VariationStyleSchemeLstMapperVsdx : VsdxMapper
    {
        #region Private fields
        private VariationStyleSchemeLst m_VariationStyleSchemeLst;
        #endregion

        #region Public Constructors
        public VariationStyleSchemeLstMapperVsdx(VariationStyleSchemeLst variationStyleSchemeLst, VsdxXmlHelper xmlHelper)
            : base(variationStyleSchemeLst.Node, xmlHelper)
        {
            m_VariationStyleSchemeLst = variationStyleSchemeLst;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.VariationStyleScheme)
                {
                    NewVariationStyleScheme();
                }

            }
        }
        

        #endregion

        #region Load

        public void NewVariationStyleScheme()
        {
            VariationStyleScheme varScheme = new VariationStyleScheme(Node);
            new VariationStyleSchemeMapperVsdx(varScheme, XmlHelperR).Load();
            varScheme.IX = m_VariationStyleSchemeLst.Add(varScheme);
        }

        #endregion Load
    }
}