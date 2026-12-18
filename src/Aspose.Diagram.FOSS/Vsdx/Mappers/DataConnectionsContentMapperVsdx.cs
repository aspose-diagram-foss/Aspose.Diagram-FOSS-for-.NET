namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Window class (Vsdx).
    /// </summary>
    internal class DataConnectionsContentMapperVsdx : VsdxMapper
    {

        #region Private fields

        private Diagram m_Diagram;
        private DataConnectionCollection m_dcs;

        #endregion

        #region Public Constructors

        public DataConnectionsContentMapperVsdx(Diagram diagram, DataConnectionCollection dataConnections, VsdxXmlHelper xmlHelper)
            : base(diagram.Node, xmlHelper)
        {
            m_Diagram = diagram;
            m_dcs = dataConnections;
        }

        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == "DataConnection")
                {
                    LoadDataConnection();
                }
   
            }
        }
        protected override void ReadAttributes()
        {
            m_dcs.NextID = (uint)XmlHelperR.ReadAttributeInt(DiagramConst.NextID, m_dcs.NextID);

        }

        #endregion

        #region Private methods

        #region Load

        public void LoadDataConnection()
        {
            DataConnection dataConnection = new DataConnection(m_dcs.Node);
            new DataConnectionMapperVsdx(m_Diagram, dataConnection, XmlHelperR).Load();
            m_dcs.Add(dataConnection);
        }
        #endregion



        #endregion
    }
}
