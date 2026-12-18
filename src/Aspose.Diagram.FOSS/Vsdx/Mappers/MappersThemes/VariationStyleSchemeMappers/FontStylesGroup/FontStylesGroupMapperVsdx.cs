using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FontStylesGroup class (Vsdx).
    /// </summary>
    internal class FontStylesGroupMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FontStylesGroup m_FontStylesGroup;
        #endregion

        #region Public Constructors
        public FontStylesGroupMapperVsdx(FontStylesGroup fontStylesGroup, VsdxXmlHelper xmlHelper)
            : base(fontStylesGroup.Node, xmlHelper)
        {
            m_FontStylesGroup = fontStylesGroup;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FontStyles)
                {
                    LoadFontStyles();
                }
                else if (element.Value == VsdxConst.Themes.ConnectorFontStyles)
                {
                    LoadConnectorFontStyles();
                }

            }
        }
        
        #endregion

        #region Load

        public void LoadFontStyles()
        {
            new FontPropsCollectionMapperVsdx(m_FontStylesGroup.FontStyles, XmlHelperR).Load();
        }

        public void LoadConnectorFontStyles()
        {
            new FontPropsCollectionMapperVsdx(m_FontStylesGroup.ConnectorFontStyles, XmlHelperR).Load();
        }

        #endregion Load
    }
}
