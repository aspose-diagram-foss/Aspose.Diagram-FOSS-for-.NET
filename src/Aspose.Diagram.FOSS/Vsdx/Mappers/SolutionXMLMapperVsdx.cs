namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Page object.
    /// </summary>
    internal class SolutionXMLMapperVsdx : VsdxMapper
    {
        #region Private fields
        private SolutionXML m_solution;
        private Diagram m_diagram;
        #endregion

        #region Public Constructors
        public SolutionXMLMapperVsdx(Diagram diagram, SolutionXML solution, VsdxXmlHelper xmlHelper)
            : base(solution.Node, xmlHelper)
        {
            m_diagram = diagram;
            m_solution = solution;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Rel)
                {
                    LoadRelId();
                }

            }
        }
        

        protected override void ReadAttributes()
        {
            m_solution.Name = XmlHelperR.ReadAttribute(DGConst.Name, m_solution.Name);

        }


        #endregion

        #region Private methods

        #region Load

     
        public void LoadRelId()
        {
            m_solution.RelId = XmlHelperR.ReadAttribute(VsdxConst.RelId, string.Empty);
        }

        #endregion Load


   
        #endregion



    }
}
