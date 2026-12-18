using Aspose.Diagram.Themes;
using Aspose.Diagram.Pal;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for SchemeColor class (Vsdx).
    /// </summary>
    internal class SchemeColorMapperVsdx : VsdxMapper
    {
        #region Private fields
        private SchemeColor m_SchemeColor;
        #endregion

        #region Public Constructors
        public SchemeColorMapperVsdx(SchemeColor schemeColor, VsdxXmlHelper xmlHelper)
            : base(schemeColor.Node, xmlHelper)
        {
            m_SchemeColor = schemeColor;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            string stringColorValue = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            m_SchemeColor.SchemeClr = GetSchemeColorValueFromString(stringColorValue);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Alpha)
                {
                    LoadAlpha();
                }
                else if (element.Value == VsdxConst.Themes.SatMod)
                {
                    LoadSatMod();
                }
                else if (element.Value == VsdxConst.Themes.LumMod)
                {
                    LoadLumMod();
                }
                else if (element.Value == VsdxConst.Themes.Shade)
                {
                    LoadShade();
                }
                else if (element.Value == VsdxConst.Themes.Tint)
                {
                    LoadTint();
                }
            }
        }
        

        #endregion


        public void LoadAlpha()
        {
            string val = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (val != null && val.Length != 0)
            {
                m_SchemeColor.Alpha = PalFormatter.ParseInt(val);
            }
        }
        public void LoadSatMod()
        {
            string val = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (val != null && val.Length != 0)
            {
                m_SchemeColor.SatMod = PalFormatter.ParseInt(val);
            }
        }
        public void LoadLumMod()
        {
            string val = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (val != null && val.Length != 0)
            {
                m_SchemeColor.LumMod = PalFormatter.ParseInt(val);
            }
        }
        public void LoadShade()
        {
            string val = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (val != null && val.Length != 0)
            {
                m_SchemeColor.Shade = PalFormatter.ParseInt(val);
            }
        }
        public void LoadTint()
        {
            string val = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            if (val != null && val.Length != 0)
            {
                m_SchemeColor.Tint = PalFormatter.ParseInt(val);
            }
        }
        private SchemeColorValue GetSchemeColorValueFromString(string sValue)
        {
            switch (sValue)
            {
                case "accent1":
                    return SchemeColorValue.Accent1;
                case "accent2":
                    return SchemeColorValue.Accent2;
                case "accent3":
                    return SchemeColorValue.Accent3;
                case "accent4":
                    return SchemeColorValue.Accent4;
                case "accent5":
                    return SchemeColorValue.Accent5;
                case "accent6":
                    return SchemeColorValue.Accent6;
                case "bg1":
                    return SchemeColorValue.Bg1;
                case "bg2":
                    return SchemeColorValue.Bg2;
                case "dk1":
                    return SchemeColorValue.Dk1;
                case "dk2":
                    return SchemeColorValue.Dk2;
                case "folHlink":
                    return SchemeColorValue.FolHlink;
                case "hlink":
                    return SchemeColorValue.Hlink;
                case "lt1":
                    return SchemeColorValue.Lt1;
                case "lt2":
                    return SchemeColorValue.Lt2;
                case "tx1":
                    return SchemeColorValue.Tx1;
                case "tx2":
                    return SchemeColorValue.Tx2;
                default:
                    return SchemeColorValue.PhClr;
            }
        }
    }
}