namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Pages Collection class (Vsdx).
    /// </summary>
    internal class PagesMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public PagesMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Pages.Node, xmlHelper)
		{
            m_diagram = diagram;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == PageConst.Page)
                {
                    NewPage();
                }

            }
        }

        

	    #endregion

        #region Load

        public void NewPage()
        {
            Page newPage = new Page(Node);
            new PageMapperVsdx(m_diagram, newPage, XmlHelperR).Load();
            m_diagram.Pages.Add(newPage);
        }

        #endregion Load
    }
}
