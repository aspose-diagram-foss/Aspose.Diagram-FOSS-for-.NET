namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Pages Collection class (Vsdx).
    /// </summary>
    internal class SolutionMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_diagram;
        private SolutionXML m_solution;
        #endregion

        #region Public Constructors
        public SolutionMapperVsdx(Diagram diagram, SolutionXML solutionXml, VsdxXmlHelper xmlHelper)
            : base(solutionXml.Node, xmlHelper)
        {
            m_diagram = diagram;
            m_solution = solutionXml;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == DGConst.SolutionXML)
                {
                    LoadName();
                }

            }
        }

        


        #endregion

        #region Load

        public void LoadName()
        {
            m_solution.XmlValue = XmlHelperR.ReadXmlValue(DGConst.SolutionXML);
        }

      

        #endregion Load
    }
}
