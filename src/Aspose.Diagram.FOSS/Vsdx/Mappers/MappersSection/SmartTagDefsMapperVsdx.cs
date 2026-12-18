namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for SmartTagDefs class (Vsdx).
    /// </summary>
    internal class SmartTagDefsMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private SmartTagDef m_Def;
        private SmartTagDefCollection m_Defs;
        #endregion

        #region Public Constructors 
        public SmartTagDefsMapperVsdx(Node parentNode,
            SmartTagDefCollection defs, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Defs = defs;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))//some element exist 
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewSmartTagDef();
                        break;
                    case DGConst.SmartTagDefConst.X:
                        LoadX();
                        break;
                    case DGConst.SmartTagDefConst.Y:
                        LoadY();
                        break;
                    case DGConst.SmartTagDefConst.TagName:
                        LoadTagName();
                        break;
                    case DGConst.SmartTagDefConst.XJustify:
                        LoadXJustify();
                        break;
                    case DGConst.SmartTagDefConst.YJustify:
                        LoadYJustify();
                        break;
                    case DGConst.SmartTagDefConst.DisplayMode:
                        LoadDisplayMode();
                        break;
                    case DGConst.SmartTagDefConst.ButtonFace:
                        LoadButtonFace();
                        break;
                    case DGConst.SmartTagDefConst.Disabled:
                        LoadDisabled();
                        break;
                    case DGConst.SmartTagDefConst.Description:
                        LoadDescription();
                        break;
                }
            }
        }


        #endregion

        #region Private methods

        public void NewSmartTagDef()
        {
            m_Def = new SmartTagDef(this.Node);
            m_Def.Name = XmlHelperR.ReadAttribute(VsdxConst.LocalName, m_Def.Name);
            m_Def.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Def.Del);
            m_Def.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_Def.NameU);
            m_Def.ID = m_Defs.Add(m_Def) + 1;

        }

        public void LoadDisabled()
        {
            LoadValue(m_Def.Disabled);
        }
        public void LoadX()
        {
            LoadValue(m_Def.X);
        }

        public void LoadY()
        {
            LoadValue(m_Def.Y);
        }

        public void LoadTagName()
        {
            LoadValue(m_Def.TagName);
        }

        public void LoadXJustify()
        {
            LoadValue(m_Def.XJustify.Ufe);
            m_Def.XJustify.Value = (XJustifyValue)XmlHelperR.ReadIntValue();
        }

        public void LoadYJustify()
        {
            LoadValue(m_Def.YJustify.Ufe);
            m_Def.YJustify.Value = (YJustifyValue)XmlHelperR.ReadIntValue();
        }

        public void LoadDisplayMode()
        {
            LoadValue(m_Def.DisplayMode.Ufe);
            m_Def.DisplayMode.Value = (DisplayModeSmartTagDefValue)XmlHelperR.ReadIntValue();
        }

        public void LoadButtonFace()
        {
            LoadValue(m_Def.ButtonFace);
        }

        public void LoadDescription()
        {
            LoadValue(m_Def.Description);
        }
        #endregion

    }
}
