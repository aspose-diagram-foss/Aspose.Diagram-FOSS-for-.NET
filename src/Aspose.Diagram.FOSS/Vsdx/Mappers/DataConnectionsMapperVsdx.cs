namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Windows Collection class (Vsdx).
    /// </summary>
    internal class DataConnectionsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_Diagram;
        #endregion

        #region Public Constructors
        public DataConnectionsMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Node, xmlHelper)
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
                if (element.Value == "DataConnections")
                {
                    LoadDataConnections();
                }

            }
        }
        
        #endregion

        #region Load

        public void LoadDataConnections()
        {
            new DataConnectionsContentMapperVsdx(m_Diagram,m_Diagram.DataConnections, XmlHelperR).Load();
        }

        #endregion Load
    }
}
