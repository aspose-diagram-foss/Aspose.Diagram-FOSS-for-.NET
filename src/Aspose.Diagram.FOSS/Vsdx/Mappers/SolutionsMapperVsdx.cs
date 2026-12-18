namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Pages Collection class (Vsdx).
    /// </summary>
    internal class SolutionsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_diagram;
        #endregion

        #region Public Constructors
        public SolutionsMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.SolutionXMLs.Node, xmlHelper)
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
                if (element.Value == DGConst.Solution)
                {
                    NewSolution();
                }

            }
        }
        

        #endregion

        #region Load

        public void NewSolution()
        {
            SolutionXML newSolution = new SolutionXML(Node);
            new SolutionXMLMapperVsdx(m_diagram, newSolution, XmlHelperR).Load();
            m_diagram.SolutionXMLs.Add(newSolution);
        }

        #endregion Load
    }
}
