namespace Aspose.Diagram
{
    /// <summary>
    /// Represents connector rule between two shapes with a connector,Including which connection point of which shape it starts from, the end shape and its connection point.
    /// </summary>
    public class ConnectorRule
    {
        #region Private Fields
        private long m_StartShapeId = ShareConst.LongDefault;
        private long m_EndShapeId = ShareConst.LongDefault;
        private Connection m_StartShapeConnection = null;
        private Connection m_EndShapeConnection = null;
        #endregion

       #region Public Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        internal ConnectorRule() 
		{
		}

        internal ConnectorRule(long startShapeId,Connection startShapeConnection,long endShapeId,Connection endShapeConnection)
        {
            m_StartShapeId = startShapeId;
            m_StartShapeConnection = startShapeConnection;
            m_EndShapeId = endShapeId;
            m_EndShapeConnection = endShapeConnection;
        }
		#endregion

        #region Public properties

        /// <summary>
        /// The shape from which a connection is made.
        /// </summary>
        public long StartShapeId
        {
            get 
            {
                return m_StartShapeId;
            }
        }

        internal void SetInternalStartShapeId(long id)
        {
            m_StartShapeId = id;
        }

        /// <summary>
        /// The shape's connection from which a connection is made.
        /// </summary>
        public Connection StartShapeConnection
        {
            get
            {
                return m_StartShapeConnection;
            }

        }

        internal void SetInternalStartShapeConnection(Connection cn)
        {
            m_StartShapeConnection = cn;
        }
        /// <summary>
        /// The shape's connection to which a connection is made.
        /// </summary>
        public Connection EndShapeConnection
        {
            get
            {
                return m_EndShapeConnection;
            }

        }


        internal void SetInternalEndShapeConnection(Connection cn)
        {
            m_EndShapeConnection = cn;
        }
        /// <summary>
        /// The shape to which a connection is made.
        /// </summary>
        public long EndShapeId
        {
            get
            {
                return m_EndShapeId;
            }
        }


        internal void SetInternalEndShapeId(long id)
        {
            m_EndShapeId = id;
        }

        #endregion
    }
}
