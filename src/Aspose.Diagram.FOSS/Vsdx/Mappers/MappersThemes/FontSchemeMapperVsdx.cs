using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FontSchemeMapperVsdx class (Vsdx).
    /// </summary>
    internal class FontSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FontScheme m_FontScheme;
        #endregion

        #region Public Constructors
        public FontSchemeMapperVsdx(FontScheme sheme, VsdxXmlHelper xmlHelper)
            : base(sheme.Node, xmlHelper)
        {
            m_FontScheme = sheme;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_FontScheme.Name = XmlHelperR.ReadAttribute(VsdxConst.Themes.Name, m_FontScheme.Name);
        }

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SchemeID)
                {
                    LoadSchemeId();
                }
                else if (element.Value == VsdxConst.Themes.MajorFont)
                {
                    LoadMajorFont();
                }
                else if (element.Value == VsdxConst.Themes.MinorFont)
                {
                    LoadMinorFont();
                }          
            }
        }
        
        #endregion

        #region Load
        public void LoadSchemeId()
        {
            m_FontScheme.SchemeID = XmlHelperR.ReadAttributeInt(
                VsdxConst.Themes.SchemeEnum, ShareConst.IntDefault);
        }
        public void LoadMajorFont()
        {
            new TextFontCollectionMapperVsdx(m_FontScheme.MajorFont, XmlHelperR).Load();
        }

        public void LoadMinorFont()
        {
            new TextFontCollectionMapperVsdx(m_FontScheme.MinorFont, XmlHelperR).Load();
        }

        #endregion Load
    }
}
