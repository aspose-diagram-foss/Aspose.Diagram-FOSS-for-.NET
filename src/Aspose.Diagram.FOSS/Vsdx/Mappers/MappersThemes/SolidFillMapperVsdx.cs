using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class SolidFillMapperVsdx : VsdxMapper
    {
        #region Private fields
        private SolidFill m_SolidFill;
        #endregion

        #region Public Constructors
        public SolidFillMapperVsdx(SolidFill solidFill, VsdxXmlHelper xmlHelper)
            : base(solidFill.Node, xmlHelper)
        {
            m_SolidFill = solidFill;
        }
        #endregion

        #region Protected methods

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

        public void LoadRgbColor()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_SolidFill.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }
        }

        public void LoadSchemeColor()
        {
            new SchemeColorMapperVsdx(m_SolidFill.SchemeColor, XmlHelperR).Load();
        }

        
        #endregion Load
    }
}