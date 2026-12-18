namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Window class (Vsdx).
	/// </summary>
    internal class WindowMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Window m_Window;
	    private Diagram m_Diagram;
		#endregion

		#region Public Constructors 
        public WindowMapperVsdx(Diagram diagram, Window window, VsdxXmlHelper xmlHelper)
            : base(window.Node, xmlHelper)
		{
            m_Diagram = diagram;
            m_Window = window;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                switch (element.Value)
                {
                    case WindowConst.StencilGroup:
                        LoadStencilGroup();
                        break;
                    case WindowConst.StencilGroupPos:
                        LoadStencilGroupPos();
                        break;
                    case WindowConst.ShowRulers:
                        LoadShowRulers();
                        break;
                    case WindowConst.ShowGrid:
                        LoadShowGrid();
                        break;
                    case WindowConst.ShowPageBreaks:
                        LoadShowPageBreaks();
                        break;
                    case WindowConst.ShowGuides:
                        LoadShowGuides();
                        break;
                    case WindowConst.ShowConnectionPoints:
                        LoadShowConnectionPoints();
                        break;
                    case WindowConst.GlueSettings:
                        LoadGlueSettings();
                        break;
                    case WindowConst.SnapSettings:
                        LoadSnapSettings();
                        break;
                    case WindowConst.SnapExtensions:
                        LoadSnapExtensions();
                        break;
                    case WindowConst.SnapAngle:
                        LoadSnapAngle();
                        break;
                    case WindowConst.DynamicGridEnabled:
                        LoadDynamicGridEnabled();
                        break;
                    case WindowConst.TabSplitterPos:
                        LoadTabSplitterPos();
                        break;
                }
                

            }
        }
        


        protected override void ReadAttributes()
        {

            m_Window.ID = XmlHelperR.ReadAttributeInt(WindowConst.ID, m_Window.ID);        
            string windowType = XmlHelperR.ReadAttribute(WindowConst.WindowType, MiscUtils.WindowTypeValueToString(m_Window.WindowType));
            m_Window.WindowType = MiscUtils.WindowTypeValueFromString(windowType);
            
            m_Window.WindowState = (WindowStateValue)XmlHelperR.ReadAttributeInt(WindowConst.WindowState, (int)m_Window.WindowState);
            m_Window.Document = XmlHelperR.ReadAttribute(WindowConst.Document, m_Window.Document);
            m_Window.WindowLeft = XmlHelperR.ReadAttributeInt(WindowConst.WindowLeft, m_Window.WindowLeft);
            m_Window.WindowTop = XmlHelperR.ReadAttributeInt(WindowConst.WindowTop, m_Window.WindowTop);
            m_Window.WindowWidth = XmlHelperR.ReadAttributeLong(WindowConst.WindowWidth, m_Window.WindowWidth);
            m_Window.WindowHeight = XmlHelperR.ReadAttributeLong(WindowConst.WindowHeight, m_Window.WindowHeight);
            m_Window.Master = m_Diagram.Masters.GetMaster(XmlHelperR.ReadAttributeInt(WindowConst.Master, ShareConst.IntDefault_));

            string containerType = XmlHelperR.ReadAttribute(WindowConst.ContainerType, MiscUtils.ContainerTypeValueToString(m_Window.ContainerType));
            m_Window.ContainerType = MiscUtils.ContainerTypeValueFromString(containerType);
            
            m_Window.Container = XmlHelperR.ReadAttributeInt(WindowConst.Container, m_Window.Container);
            m_Window.Sheet = XmlHelperR.ReadAttributeInt(WindowConst.Sheet, m_Window.Sheet);
            m_Window.ReadOnly = XmlHelperR.ReadAttributeBool(WindowConst.ReadOnly, m_Window.ReadOnly);
            m_Window.ParentWindow = XmlHelperR.ReadAttributeInt(WindowConst.ParentWindow, m_Window.ParentWindow);
            m_Window.Page = m_Diagram.Pages.GetPage(XmlHelperR.ReadAttributeInt(WindowConst.Page, ShareConst.IntDefault_));
            m_Window.ViewScale = XmlHelperR.ReadAttributeDouble(WindowConst.ViewScale, m_Window.ViewScale);
            m_Window.ViewCenterX = XmlHelperR.ReadAttributeDouble(WindowConst.ViewCenterX, m_Window.ViewCenterX);
            m_Window.ViewCenterY = XmlHelperR.ReadAttributeDouble(WindowConst.ViewCenterY, m_Window.ViewCenterY);

        }

        
		#endregion

		#region Private methods

        #region Load
        public void LoadStencilGroup()
        {
            m_Window.StencilGroup = XmlHelperR.ReadTextValue();
        }
        public void LoadStencilGroupPos()
        {
            m_Window.StencilGroupPos = XmlHelperR.ReadIntValue();
        }
        public void LoadShowRulers()
        {
            m_Window.ShowRulers = XmlHelperR.ReadBoolValue();
        }
        public void LoadShowGrid()
        {
            m_Window.ShowGrid = XmlHelperR.ReadBoolValue();
        }
        public void LoadShowPageBreaks()
        {
            m_Window.ShowPageBreaks = XmlHelperR.ReadBoolValue();
        }
        public void LoadShowGuides()
        {
            m_Window.ShowGuides = XmlHelperR.ReadBoolValue();
        }
        public void LoadShowConnectionPoints()
        {
            m_Window.ShowConnectionPoints = XmlHelperR.ReadBoolValue();
        }
        public void LoadGlueSettings()
        {
            m_Window.GlueSettings = (GlueSettingsValue)XmlHelperR.ReadIntValue();
        }
        public void LoadSnapSettings()
        {
            m_Window.SnapSettings = (SnapSettingsValue)XmlHelperR.ReadIntValue();
        }
        public void LoadSnapExtensions()
        {
            m_Window.SnapExtensions = (SnapExtensionsValue)XmlHelperR.ReadIntValue();
        }
        public void LoadSnapAngles()
        {

        }
        public void LoadSnapAngle()
        {
            double value = XmlHelperR.ReadDoubleValue();
            m_Window.SnapAngles.Add(value);
        }
        public void LoadDynamicGridEnabled()
        {
            m_Window.DynamicGridEnabled = XmlHelperR.ReadBoolValue();
        }

        public void LoadTabSplitterPos()
        {
            m_Window.TabSplitterPos = XmlHelperR.ReadDoubleValue();
        }
		#endregion

        

        #endregion
    }
}
