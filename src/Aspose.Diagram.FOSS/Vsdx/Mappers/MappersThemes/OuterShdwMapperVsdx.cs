using Aspose.Diagram.Themes;
using Aspose.Diagram.Pal;
using System.Text.RegularExpressions;
using System.Drawing;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for OuterShdw class (Vsdx).
    /// </summary>
    internal class OuterShdwMapperVsdx : VsdxMapper
    {
        #region Private fields
        private OuterShdw m_OuterShdw;
        #endregion

        #region Public Constructors
        public OuterShdwMapperVsdx(OuterShdw outerShdw, VsdxXmlHelper xmlHelper)
            : base(outerShdw.Node, xmlHelper)
        {
            m_OuterShdw = outerShdw;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            string blurrad = XmlHelperR.ReadAttribute(VsdxConst.Themes.BlurRad, ShareConst.Empty);
            if (blurrad != null && blurrad.Length != 0)
            {
                m_OuterShdw.m_BlurRadius = PalFormatter.ParseInt(blurrad);
            }

            string dist = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dist, ShareConst.Empty);
            if (dist != null && dist.Length != 0)
            {
                m_OuterShdw.m_Distance = PalFormatter.ParseInt(dist);
            }

            string dir = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dir, ShareConst.Empty);
            if (dir != null && dir.Length != 0)
            {
                m_OuterShdw.m_Direction = PalFormatter.ParseInt(dir);
            }

            string rs = XmlHelperR.ReadAttribute(VsdxConst.Themes.RotWithShape, ShareConst.Empty);
            m_OuterShdw.RotWithShape = rs == "0" ? false : true;
            
            string kx = XmlHelperR.ReadAttribute(VsdxConst.Themes.Kx, ShareConst.Empty);
            if (kx != null && kx.Length != 0)
            {
                m_OuterShdw.Kx = PalFormatter.ParseInt(kx);
            }

            string ky = XmlHelperR.ReadAttribute(VsdxConst.Themes.Ky, ShareConst.Empty);
            if (ky != null && ky.Length != 0)
            {
                m_OuterShdw.Ky = PalFormatter.ParseInt(ky);
            }

            string sx = XmlHelperR.ReadAttribute(VsdxConst.Themes.Sx, ShareConst.Empty);
            if (sx != null && sx.Length != 0)
            {
                Regex reg = new Regex("-?[0-9]+(\\.[0-9]+)?%");
                if(reg.IsMatch(sx))
                    m_OuterShdw.Sx = double.Parse(sx.Trim('%')) / 100d;
            }

            string sy = XmlHelperR.ReadAttribute(VsdxConst.Themes.Sy, ShareConst.Empty);
            if (sy != null && sy.Length != 0)
            {
                Regex reg = new Regex("-?[0-9]+(\\.[0-9]+)?%");
                if (reg.IsMatch(sy))
                    m_OuterShdw.Sy = double.Parse(sy.Trim('%')) / 100d;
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
            new SchemeColorMapperVsdx(m_OuterShdw.SchemeColor, XmlHelperR).Load();
        }

        public void LoadSrgbClr()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_OuterShdw.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }

            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, VsdxConst.Themes.SrgbClr))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Alpha)
                {
                    string sAlpha = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
                    if (sAlpha.Length > 0)
                    {
                        double alpha = PalFormatter.ParseInt(sAlpha) / 100000d;
                        m_OuterShdw.RgbClr = Color.FromArgb((int)(alpha * 255), m_OuterShdw.RgbClr);
                    }
                }
            }
        }
        public void LoadAlpha()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_OuterShdw.Alpha = PalFormatter.ParseInt(sColor);
            }
        }
        #endregion Load

    }
}