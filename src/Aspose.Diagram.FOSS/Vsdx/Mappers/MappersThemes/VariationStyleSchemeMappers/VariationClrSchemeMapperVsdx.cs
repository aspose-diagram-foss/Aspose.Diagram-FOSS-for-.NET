using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for ClrScheme class (Vsdx).
    /// </summary>
    internal class VariationClrSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private VariationColorScheme m_VariationClrScheme;
        private VariationColorSchemeCollection m_VariationClrSchemeLst;
        #endregion

        #region Public Constructors
        public VariationClrSchemeMapperVsdx(VariationColorSchemeCollection variationClrSchemeLst, VsdxXmlHelper xmlHelper)
            : base(variationClrSchemeLst.Node, xmlHelper)
        {
            m_VariationClrSchemeLst = variationClrSchemeLst;
        }
        #endregion

        #region Protected methods

        
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.VariationClrScheme)
                {
                    LoadVariationClrScheme();
                }
                else if (element.Value == VsdxConst.Themes.VarColor1)
                {
                    LoadVarColor1();
                }
                else if (element.Value == VsdxConst.Themes.VarColor2)
                {
                    LoadVarColor2();
                }
                else if (element.Value == VsdxConst.Themes.VarColor3)
                {
                    LoadVarColor3();
                }
                else if (element.Value == VsdxConst.Themes.VarColor4)
                {
                    LoadVarColor4();
                }
                else if (element.Value == VsdxConst.Themes.VarColor5)
                {
                    LoadVarColor5();
                }
                else if (element.Value == VsdxConst.Themes.VarColor6)
                {
                    LoadVarColor6();
                }
                else if (element.Value == VsdxConst.Themes.VarColor7)
                {
                    LoadVarColor7();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadVariationClrScheme()
        {
            m_VariationClrScheme = new VariationColorScheme(Node);
            m_VariationClrScheme.IX = m_VariationClrSchemeLst.Add(m_VariationClrScheme);
            string monotone = XmlHelperR.ReadAttribute("monotone", "");
            m_VariationClrScheme.IsMonotone = monotone == "1";
        }

        public void LoadVarColor1()
        {
            m_VariationClrScheme.VarColor1 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor2()
        {
            m_VariationClrScheme.VarColor2 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor3()
        {
            m_VariationClrScheme.VarColor3 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor4()
        {
            m_VariationClrScheme.VarColor4 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor5()
        {
            m_VariationClrScheme.VarColor5 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor6()
        {
            m_VariationClrScheme.VarColor6 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadVarColor7()
        {
            m_VariationClrScheme.VarColor7 = XmlHelperR.LoadSRGBColor();
        }

        #endregion Load
    }
}