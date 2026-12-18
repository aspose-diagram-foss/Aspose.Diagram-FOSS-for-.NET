using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FontProps class (Vsdx).
    /// </summary>
    internal class FontPropsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FontProps m_FontProps;
        #endregion

        #region Public Constructors
        public FontPropsMapperVsdx(FontProps fontProps, VsdxXmlHelper xmlHelper)
            : base(fontProps.Node, xmlHelper)
        {
            m_FontProps = fontProps;
        }
        #endregion

        #region Protected methods


        protected override void ReadAttributes()
        {
            m_FontProps.Style = (StyleValue)XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Style,
                (int)m_FontProps.Style);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SrgbClr)
                {
                    LoadRgbColor();
                }
                else if (element.Value == VsdxConst.Themes.SchemeColor)
                {
                    LoadSchemeColor();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadSchemeColor()
        {
            new SchemeColorMapperVsdx(m_FontProps.SchemeColor, XmlHelperR).Load();
        }

        public void LoadRgbColor()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_FontProps.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }
        }

        #endregion Load

    }
}