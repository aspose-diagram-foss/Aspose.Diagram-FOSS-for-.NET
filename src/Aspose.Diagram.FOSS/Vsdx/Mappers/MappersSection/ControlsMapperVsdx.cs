namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for Control class (Vsdx).
    /// </summary>
    internal class ControlsMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private ControlCollection m_Controls;
        private Control m_Control;
        #endregion

        #region Public Constructors
        public ControlsMapperVsdx(Node parentNode,ControlCollection controls, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Controls = controls;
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
                        NewControl();
                        break;
                    case DGConst.ControlConst.X:
                        LoadX();
                        break;
                    case DGConst.ControlConst.Y:
                        LoadY();
                        break;
                    case DGConst.ControlConst.XDyn:
                        LoadXDyn();
                        break;
                    case DGConst.ControlConst.YDyn:
                        LoadYDyn();
                        break;
                    case DGConst.ControlConst.XCon:
                        LoadXCon();
                        break;
                    case DGConst.ControlConst.YCon:
                        LoadYCon();
                        break;
                    case  DGConst.ControlConst.CanGlue:
                        LoadCanGlue();
                        break;
                    case DGConst.ControlConst.Prompt:
                        LoadPrompt();
                        break;
                }

            }
        }
        


        #endregion

        #region Private methods

        #region Load

        public void NewControl()
        {
            m_Control = new Control(this.Node);
            m_Control.Name = XmlHelperR.ReadAttribute(VsdxConst.N, m_Control.Name);
            m_Control.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_Control.NameU);
            m_Control.ID = m_Controls.Add(m_Control) + 1;
           
        }
        public void LoadX()
        {
            LoadValue(m_Control.X);
        }

        public void LoadY()
        {
            LoadValue(m_Control.Y);
        }

        public void LoadXDyn()
        {
            LoadValue(m_Control.XDyn);
        }

        public void LoadYDyn()
        {
            LoadValue(m_Control.YDyn);
        }

        public void LoadXCon()
        {
            LoadValue(m_Control.XCon.Ufe);
            m_Control.XCon.Value = (ConValue)XmlHelperR.ReadIntValue();
        }

        public void LoadYCon()
        {
            LoadValue(m_Control.YCon.Ufe);
            m_Control.YCon.Value = (ConValue)XmlHelperR.ReadIntValue();
        }

        public void LoadCanGlue()
        {
            LoadValue(m_Control.CanGlue);
        }

        public void LoadPrompt()
        {
            LoadValue(m_Control.Prompt);
        }
        #endregion

        

        #endregion

    }
}
