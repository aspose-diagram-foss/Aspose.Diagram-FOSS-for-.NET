using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class PattFillMapperVsdx : VsdxMapper
    {
        #region Private fields
        private PattFill m_PattFill;
        private bool isFg;
        #endregion

        #region Public Constructors
        public PattFillMapperVsdx(PattFill solidFill, VsdxXmlHelper xmlHelper)
            : base(solidFill.Node, xmlHelper)
        {
            m_PattFill = solidFill;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FgClr)
                {
                    LoadFgClr();
                }
                else if (element.Value == VsdxConst.Themes.BgClr)
                {
                    LoadBgClr();
                }
                else if (element.Value == VsdxConst.Themes.BgClr)
                {
                    LoadBgClr();
                }
                else if (element.Value == VsdxConst.Themes.SrgbClr)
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
        public void LoadFgClr()
        {
            this.isFg = true;
        }
        public void LoadBgClr()
        {
            this.isFg = false;
        }
        public void LoadRgbColor()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                if(isFg)
                    m_PattFill.FgClr_Color = MiscUtils.ColorFromString("#" + sColor);
                else
                    m_PattFill.BgClr_Color = MiscUtils.ColorFromString("#" + sColor);
            }
        }

        public void LoadSchemeColor()
        {
            if(isFg)
                new SchemeColorMapperVsdx(m_PattFill.FgClr_SchemeColor, XmlHelperR).Load();
            else
                new SchemeColorMapperVsdx(m_PattFill.BgClr_SchemeColor, XmlHelperR).Load();
        }

        
        #endregion Load
    }
}