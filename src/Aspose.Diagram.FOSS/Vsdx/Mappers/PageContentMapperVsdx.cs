using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Pages Collection class (Vsdx).
    /// </summary>
    internal class PageContentMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_diagram;
        private Page m_page;
		#endregion

		#region Public Constructors 
        public PageContentMapperVsdx(Diagram diagram, Page page, VsdxXmlHelper xmlHelper)
            : base(page.Node, xmlHelper)
		{
            m_diagram = diagram;
            m_page = page;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            try
            {
                NullableString element = new NullableString();
                element.Value = "";
                while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
                {
                    if (element.Value == ShapeConst.Shapes)
                    {
                        LoadShapes();
                    }
                    else if (element.Value == ConnectConst.Connect)
                    {
                        LoadConnect();
                    }

                }
            }
            catch(Exception)
            {
                //ignored
            }
        }

        


	    #endregion

        #region Load

        public void LoadShapes()
        {
            new ShapesMapperVsdx(null, m_diagram, m_page.Shapes, XmlHelperR).Load();
        }

        
        public void LoadConnect()
        {
            Connect connect = new Connect(m_page.Connects.Node);
            new ConnectMapperVsdx(connect, XmlHelperR).Load();
            m_page.Connects.Add(connect);
        }

        #endregion Load
    }
}
