using Aspose.Diagram.Themes;
using Aspose.Diagram.Pal;
using System.Text.RegularExpressions;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Reflection class (Vsdx).
    /// </summary>
    internal class ReflectionMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Reflection m_Reflection;
        #endregion

        #region Public Constructors
        public ReflectionMapperVsdx(Reflection outerShdw, VsdxXmlHelper xmlHelper)
            : base(outerShdw.Node, xmlHelper)
        {
            m_Reflection = outerShdw;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            string blurrad = XmlHelperR.ReadAttribute(VsdxConst.Themes.BlurRad, ShareConst.Empty);
            if (blurrad != null && blurrad.Length != 0)
            {
                m_Reflection.m_BlurRadius = PalFormatter.ParseInt(blurrad);
            }

            string dist = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dist, ShareConst.Empty);
            if (dist != null && dist.Length != 0)
            {
                m_Reflection.m_Distance = PalFormatter.ParseInt(dist);
            }

            string dir = XmlHelperR.ReadAttribute(VsdxConst.Themes.Dir, ShareConst.Empty);
            if (dir != null && dir.Length != 0)
            {
                m_Reflection.m_Direction = PalFormatter.ParseInt(dir);
            }

            string rs = XmlHelperR.ReadAttribute(VsdxConst.Themes.RotWithShape, ShareConst.Empty);
            m_Reflection.RotWithShape = rs == "0" ? false : true;

            string kx = XmlHelperR.ReadAttribute(VsdxConst.Themes.Kx, ShareConst.Empty);
            if (kx != null && kx.Length != 0)
            {
                m_Reflection.Kx = PalFormatter.ParseInt(kx);
            }

            string ky = XmlHelperR.ReadAttribute(VsdxConst.Themes.Ky, ShareConst.Empty);
            if (ky != null && ky.Length != 0)
            {
                m_Reflection.Ky = PalFormatter.ParseInt(ky);
            }

            Regex regPercentage = new Regex("-?[0-9]+(\\.[0-9]+)?%");
            string sx = XmlHelperR.ReadAttribute(VsdxConst.Themes.Sx, ShareConst.Empty);
            if (sx != null && sx.Length != 0)
            {
                if (regPercentage.IsMatch(sx))
                    m_Reflection.Sx = double.Parse(sx.Substring(0, sx.Length - 1)) / 100d;
            }

            string sy = XmlHelperR.ReadAttribute(VsdxConst.Themes.Sy, ShareConst.Empty);
            if (sy != null && sy.Length != 0)
            {
                if (regPercentage.IsMatch(sy))
                    m_Reflection.Sy = double.Parse(sx.Substring(0, sy.Length - 1)) / 100d;
            }

            string fadeDir = XmlHelperR.ReadAttribute(VsdxConst.Themes.FadeDir, ShareConst.Empty);
            if (fadeDir != null && fadeDir.Length != 0)
            {
                m_Reflection.FadeDir = PalFormatter.ParseInt(fadeDir);
            }

            Regex regPositiveFixedPercentage = new Regex("((100)|([0-9][0-9]?))(\\.[0-9][0-9]?)?%");
            string stA = XmlHelperR.ReadAttribute(VsdxConst.Themes.StA, ShareConst.Empty);
            if (stA != null && stA.Length != 0)
            {
                if (regPositiveFixedPercentage.IsMatch(stA))
                    m_Reflection.StA = double.Parse(stA.Substring(0, stA.Length - 1)) / 100d;
            }

            string endA = XmlHelperR.ReadAttribute(VsdxConst.Themes.EndA, ShareConst.Empty);
            if (endA != null && endA.Length != 0)
            {
                if (regPositiveFixedPercentage.IsMatch(endA))
                    m_Reflection.EndA = double.Parse(endA.Substring(0, endA.Length - 1)) / 100d;
            }

            string stPos = XmlHelperR.ReadAttribute(VsdxConst.Themes.StPos, ShareConst.Empty);
            if (stPos != null && stPos.Length != 0)
            {
                if (regPositiveFixedPercentage.IsMatch(stPos))
                    m_Reflection.StPos = double.Parse(stPos.Substring(0, stPos.Length - 1)) / 100d;
            }

            string endPos = XmlHelperR.ReadAttribute(VsdxConst.Themes.EndPos, ShareConst.Empty);
            if (endPos != null && endPos.Length != 0)
            {
                if (regPositiveFixedPercentage.IsMatch(endPos))
                    m_Reflection.EndPos = double.Parse(endPos.Substring(0, endPos.Length - 1)) / 100d;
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
            new SchemeColorMapperVsdx(m_Reflection.SchemeColor, XmlHelperR).Load();
        }

        public void LoadSrgbClr()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_Reflection.RgbClr = MiscUtils.ColorFromString("#" + sColor);
            }
        }
        public void LoadAlpha()
        {
            string sColor = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (sColor.Length > 0)
            {
                m_Reflection.Alpha = PalFormatter.ParseInt(sColor);
            }
        }
        #endregion Load

    }
}