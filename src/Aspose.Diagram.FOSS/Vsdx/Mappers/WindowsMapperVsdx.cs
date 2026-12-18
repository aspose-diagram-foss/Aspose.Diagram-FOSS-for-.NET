namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Windows Collection class (Vsdx).
    /// </summary>
    internal class WindowsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_Diagram;
		#endregion

		#region Public Constructors 
        public WindowsMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Windows.Node, xmlHelper)
		{
            m_Diagram = diagram;
		}
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == WindowConst.Window)
                {
                    LoadWindow();
                }
                else if(element.Value == DiagramConst.Windows)
                {
                    m_Diagram.Windows.ClientWidth = XmlHelperR.ReadAttributeInt(DiagramConst.ClientWidth, m_Diagram.Windows.ClientWidth);
                    m_Diagram.Windows.ClientHeight = XmlHelperR.ReadAttributeInt(DiagramConst.ClientHeight, m_Diagram.Windows.ClientHeight);

                }

            }
        }
	    #endregion

        #region Load

        public void LoadWindow()
        {
            m_Diagram.CheckInterrupted();
            Window window = new Window(m_Diagram.Windows.Node);
            new WindowMapperVsdx(m_Diagram, window, XmlHelperR).Load();
            m_Diagram.Windows.Add(window);
        }

        #endregion Load
    }
}
