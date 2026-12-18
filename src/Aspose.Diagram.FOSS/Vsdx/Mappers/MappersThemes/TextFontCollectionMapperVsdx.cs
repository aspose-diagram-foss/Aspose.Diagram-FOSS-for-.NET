using System;
using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FontSchemeMapperVsdx class (Vsdx).
    /// </summary>
    internal class TextFontCollectionMapperVsdx : VsdxMapper
    {
        #region Private fields
        private TextFontCollection m_TextFontCollection;
        #endregion

        #region Public Constructors
        public TextFontCollectionMapperVsdx(TextFontCollection textFontCollection, VsdxXmlHelper xmlHelper)
            : base(textFontCollection.Node, xmlHelper)
        {
            m_TextFontCollection = textFontCollection;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Latin)
                {
                    LoadLatin();
                }
                else if (element.Value == VsdxConst.Themes.Ea)
                {
                    LoadEa();
                }
                else if (element.Value == VsdxConst.Themes.Cs)
                {
                    LoadCs();
                }
                else if (element.Value == VsdxConst.Themes.Font)
                {
                    LoadFont();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadLatin()
        {
            m_TextFontCollection.Latin = XmlHelperR.ReadAttribute(VsdxConst.Themes.Typeface, String.Empty);
        }

        public void LoadEa()
        {
            m_TextFontCollection.Ea = XmlHelperR.ReadAttribute(VsdxConst.Themes.Typeface, String.Empty);
        }

        public void LoadCs()
        {
            m_TextFontCollection.Cs = XmlHelperR.ReadAttribute(VsdxConst.Themes.Typeface, String.Empty);
        }

        public void LoadFont()
        {
            TextFont font = new TextFont();
            font.Script = XmlHelperR.ReadAttribute(VsdxConst.Themes.Script, String.Empty);
            font.Typeface = XmlHelperR.ReadAttribute(VsdxConst.Themes.Typeface, String.Empty);
            font.IX = m_TextFontCollection.Add(font);
        }

        #endregion Load
    }
}
