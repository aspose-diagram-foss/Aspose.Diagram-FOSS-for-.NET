namespace Aspose.Diagram
{
	/// <summary>
	/// DataConnection collection.
	/// </summary>
	public class DataConnectionCollection : Collection<DataConnection>
    {
        #region Private Methods
        private uint m_NextId = ShareConst.UintDefaul;
        private Node m_Node;
        #endregion

        #region Public Constructors
        internal DataConnectionCollection(Node parent) 
		{
            m_Node = new DataConnectionCollectionNode(this, parent);
		}
		#endregion

		#region Public properties
        /// <summary>
        /// The next available ID for new connections.
        /// </summary>
	    public uint NextID
	    {
	        get { return m_NextId; }
	        set { m_NextId = value; }
	    }

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.DataConnections; }
        }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the dataConnection in the collection.
		/// </summary>
		/// <param name="dataConnection"></param>
		/// <returns></returns>
		public new int Add(DataConnection dataConnection)
		{
		    dataConnection.Node.Parent = Node;
            this.InnerList.Add(dataConnection);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the dataConnection from the collection.
		/// </summary>
		/// <param name="dataConnection"></param>
		public void Remove(DataConnection dataConnection)
		{
            InnerList.Remove(dataConnection);
		}

        
        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID">ID of DataConnection<see cref="System.UInt32"/>.</param>
        /// <returns>DataConnection <see cref="Aspose.Diagram.DataConnection"/>.</returns>
        public DataConnection GetDataConnection(uint ID)
        {

            DataConnection ret = null;
            if (ID != ShareConst.UintDefaul)
            {
                foreach (DataConnection connection in InnerList)
                {
                    if (connection.ID == ID)
                    {
                        ret = connection;
                        break;
                    }
                }
            }
            return ret;
        }

		#endregion

        #region Internal Class

        internal class DataConnectionCollectionNode : Node
        {
            #region Private fields
            private DataConnectionCollection m_obj;
            #endregion

            #region Public Constructors
            internal DataConnectionCollectionNode(DataConnectionCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DataConnectionCollectionNode(DataConnectionCollection obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion
        }
        #endregion

	}
}
