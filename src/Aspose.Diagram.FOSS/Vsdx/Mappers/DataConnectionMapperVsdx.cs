namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Window class (Vsdx).
    /// </summary>
    internal class DataConnectionMapperVsdx : VsdxMapper
    {

        #region Private fields

        private Diagram m_Diagram;
        private DataConnection m_dc;

        #endregion

        #region Public Constructors

        public DataConnectionMapperVsdx(Diagram diagram, DataConnection dataConnection,VsdxXmlHelper xmlHelper)
            : base(diagram.Node, xmlHelper)
        {
            m_Diagram = diagram;
            m_dc = dataConnection;
  
        }

        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_dc.ID = (uint)XmlHelperR.ReadAttributeInt(DiagramConst.ID, 0);
            m_dc.FileName = XmlHelperR.ReadAttribute(DataConnectionConst.FileName, m_dc.FileName);
            m_dc.ConnectionString = XmlHelperR.ReadAttribute(DataConnectionConst.ConnectionString, m_dc.ConnectionString);
            m_dc.Command = XmlHelperR.ReadAttribute(DataConnectionConst.Command, m_dc.Command);
            m_dc.Timeout = XmlHelperR.ReadAttributeLong(DataConnectionConst.Timeout, m_dc.Timeout);
            m_dc.AlwaysUseConnectionFile = XmlHelperR.ReadAttributeBool(DataConnectionConst.AlwaysUseConnectionFile, m_dc.AlwaysUseConnectionFile);

        }


        #endregion

        #region Private methods




        #endregion
    }
}
