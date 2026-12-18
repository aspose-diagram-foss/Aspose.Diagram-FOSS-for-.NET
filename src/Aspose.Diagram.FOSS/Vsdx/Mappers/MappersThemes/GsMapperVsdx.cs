using Aspose.Diagram.Themes;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for gs class (Vsdx).
    /// </summary>
    internal class GsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Gs m_Gs;
        #endregion

        #region Public Constructors
        public GsMapperVsdx(Gs gradFill, VsdxXmlHelper xmlHelper)
            : base(gradFill.Node, xmlHelper)
        {
            m_Gs = gradFill;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_Gs.Pos = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Pos, 0);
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

        public void LoadRgbColor()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_Gs.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }
        }

        public void LoadSchemeColor()
        {
            new SchemeColorMapperVsdx(m_Gs.SchemeColor, XmlHelperR).Load();
        }

        #endregion Load
    }
}