using Aspose.Diagram.Themes;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for InnerShdw class (Vsdx).
    /// </summary>
    internal class InnerShdwMapperVsdx : VsdxMapper
    {
        #region Private fields
        private InnerShdw m_InnerShdw;
        #endregion

        #region Public Constructors
        public InnerShdwMapperVsdx(InnerShdw outerShdw, VsdxXmlHelper xmlHelper)
            : base(outerShdw.Node, xmlHelper)
        {
            m_InnerShdw = outerShdw;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            string blurrad = XmlHelperR.ReadAttribute(VsdxConst.Themes.BlurRad, ShareConst.Empty);
            if (blurrad != null && blurrad.Length != 0)
            {
                m_InnerShdw.m_BlurRadius = PalFormatter.ParseInt(blurrad);
            }

            string dist = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dist, ShareConst.Empty);
            if (dist != null && dist.Length != 0)
            {
                m_InnerShdw.m_Distance = PalFormatter.ParseInt(dist);
            }

            string dir = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dir, ShareConst.Empty);
            if (dir != null && dir.Length != 0)
            {
                m_InnerShdw.m_Direction = PalFormatter.ParseInt(dir);
            }

        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SchemeColor)
                {
                    LoadSchemeColor();
                }
                else if (element.Value == VsdxConst.Themes.SrgbClr)
                {
                    LoadSrgbClr();
                }
                else if (element.Value == VsdxConst.Themes.Alpha)
                {
                    LoadAlpha();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadSchemeColor()
        {
            new SchemeColorMapperVsdx(m_InnerShdw.SchemeColor, XmlHelperR).Load();
        }

        public void LoadSrgbClr()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_InnerShdw.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }
        }
        public void LoadAlpha()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_InnerShdw.Alpha = PalFormatter.ParseInt(sColor);
            }
        }
        #endregion Load

    }
}