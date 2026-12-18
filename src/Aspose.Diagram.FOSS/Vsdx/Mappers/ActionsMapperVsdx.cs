namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for acts class (Vsdx).
    /// </summary>
    internal class ActionsMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private Act m_Act;
        private ActCollection m_acts;
        #endregion

        #region Public Constructors
        public ActionsMapperVsdx(Node parentNode,
            ActCollection acts, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_acts = acts;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewAct();
                        break;
                    case DGConst.ActConst.Menu:
                        LoadMenu();
                        break;
                    case DGConst.ActConst.Action:
                        LoadAction();
                        break;
                    case DGConst.ActConst.Checked:
                        LoadChecked();
                        break;
                    case DGConst.ActConst.Disabled:
                        LoadDisabled();
                        break;
                    case DGConst.ActConst.ReadOnly:
                        LoadReadOnly();
                        break;
                    case DGConst.ActConst.Invisible:
                        LoadInvisible();
                        break;
                    case DGConst.ActConst.BeginGroup:
                        LoadBeginGroup();
                        break;
                    case DGConst.ActConst.FlyoutChild:
                        LoadFlyoutChild();
                        break;
                    case DGConst.ActConst.TagName:
                        LoadTagName();
                        break;
                    case DGConst.ActConst.ButtonFace:
                        LoadButtonFace();
                        break;
                    case DGConst.ActConst.SortKey:
                        LoadSortKey();
                        break;
                }

            }
        }



        #endregion

        #region Private methods

        public void NewAct()
        {
            m_Act = new Act(this.Node);
            m_Act.Name = XmlHelperR.ReadAttribute(VsdxConst.N, m_Act.Name);
            m_Act.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_Act.NameU);
            m_Act.Del = XmlHelperR.ReadAttributeBool(ShapeConst.Del, m_Act.Del);
            m_Act.ID = m_acts.Add(m_Act) + 1;
            
        }

        public void LoadMenu()
        {
            LoadValue(m_Act.Menu);
        }

        public void LoadAction()
        {
            try
            {
                LoadValue(m_Act.Action);
            }
            catch
            {
                //do nothing
            }
        }

        public void LoadChecked()
        {
            LoadValue(m_Act.Checked);
        }

        public void LoadDisabled()
        {
            LoadValue(m_Act.Disabled);
        }

        public void LoadReadOnly()
        {
            LoadValue(m_Act.ReadOnly);
        }

        public void LoadInvisible()
        {
            LoadValue(m_Act.Invisible);
        }

        public void LoadBeginGroup()
        {
            LoadValue(m_Act.BeginGroup);
        }
        public void LoadFlyoutChild()
        {
            LoadValue(m_Act.FlyoutChild);
        }
        public void LoadTagName()
        {
            LoadValue(m_Act.TagName);
        }

        public void LoadButtonFace()
        {
            LoadValue(m_Act.ButtonFace);
        }

        public void LoadSortKey()
        {
            LoadValue(m_Act.SortKey);
        }
        #endregion

    }
}
