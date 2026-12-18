using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Ln class (Vsdx).
    /// </summary>
    internal class LnMapperVsdx : VsdxMapper
    {
        #region Private fields
        private QkLn m_Ln;
        #endregion

        #region Public Constructors
        public LnMapperVsdx(QkLn ln, VsdxXmlHelper xmlHelper)
            : base(ln.Node, xmlHelper)
        {
            m_Ln = ln;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_Ln.LineWidth = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.W, 0);
            string sLineCap = XmlHelperR.ReadAttribute(VsdxConst.Themes.Cap, ShareConst.Empty);
            if (sLineCap.Length > 0)
                m_Ln.LineCap = GetLineCapValueFromString(sLineCap);
            string sCompoundLineType = XmlHelperR.ReadAttribute(VsdxConst.Themes.Cmpd, ShareConst.Empty);
            if (sCompoundLineType.Length > 0)
                m_Ln.CompoundLineType = GetCompoundLineTypeValueFromString(sCompoundLineType);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SolidFill)
                {
                    LoadSolidFill();
                }
                else if (element.Value == VsdxConst.Themes.PrstDash)
                {
                    LoadPrstDash();
                }

            }
        }
       

        #endregion

        #region Load

        public void LoadSolidFill()
        {
            new SolidFillMapperVsdx(m_Ln.SolidFill, XmlHelperR).Load();
        }
        public void LoadPrstDash()
        {
            string prstDash = XmlHelperR.ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
            m_Ln.PrstDashType = GetDashTypeValueFromString(prstDash);
        }
        #endregion Load

        private DashTypeValue GetDashTypeValueFromString(string sValue)
        {
            switch (sValue)
            {
                case "Dot":
                    return DashTypeValue.Dot;
                case "Dash":
                    return DashTypeValue.Dash;
                case "LgDash":
                    return DashTypeValue.LgDash;
                case "DashDot":
                    return DashTypeValue.DashDot;
                case "LgDashDot":
                    return DashTypeValue.LgDashDot;
                case "LgDashDotDot":
                    return DashTypeValue.LgDashDotDot;
                case "SysDash":
                    return DashTypeValue.SysDash;
                case "SysDot":
                    return DashTypeValue.SysDot;
                case "SysDashDot":
                    return DashTypeValue.SysDashDot;
                case "SysDashDotDot":
                    return DashTypeValue.SysDashDotDot;
                default:
                    return DashTypeValue.Solid;
            }
        }
        private CompoundLineTypeValue GetCompoundLineTypeValueFromString(string sValue)
        {
            switch (sValue)
            {
                case "ddbl":
                    return CompoundLineTypeValue.Ddbl;
                case "thickThin":
                    return CompoundLineTypeValue.ThickThin;
                case "thinThick":
                    return CompoundLineTypeValue.ThinThick;
                case "tri":
                    return CompoundLineTypeValue.Tri;
                default:
                    return CompoundLineTypeValue.Sng;
            }
        }

        private LineCapValue GetLineCapValueFromString(string sValue)
        {
            switch (sValue)
            {
                case "flat":
                    return LineCapValue.Flat;
                case "sq":
                    return LineCapValue.Square;
                default:
                    return LineCapValue.Round;
            }
        }
    }
}