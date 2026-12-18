using System.Collections.Generic;


namespace Aspose.Diagram
{
	/// <summary>
	/// Connect collection.
	/// </summary>
	public class ConnectCollection : Collection<Connect>
    {

        #region Private Fields
	    private Node m_Node;
        #endregion

        #region Public Constructors
        internal ConnectCollection(Node parent)
        {
            m_Node = new ConnectCollectionNode(this, parent);
        }
        #endregion

        #region Public properties

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return ConnectConst.Connects; }
        }
        #endregion

        #region Public methods
		/// <summary>
        /// Add the connect in the collection.
		/// </summary>
		/// <param name="connect"></param>
		/// <returns></returns>
        public new int Add(Connect connect)
		{
		    connect.Node.Parent = Node;
            this.InnerList.Add(connect);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the connect from the collection.
		/// </summary>
		/// <param name="connect"></param>
        public void Remove(Connect connect)
		{
            InnerList.Remove(connect);
		}

        /// <summary>
        /// Gets the element by Connector ID.
        /// </summary>
        /// <param name="connectorId"></param>
        /// <returns></returns>
        internal Connect GetConnectByConnectorID(int connectorId)
        {
            Connect ret = null;
            foreach (Connect item in InnerList)
            {
                if (((Connect)item).FromSheet == connectorId)
                    ret = item;
            }
            return ret;
        }

        internal ConnectCollection GetConnectByShapeID(long connectorId)
        {
            ConnectCollection ret = new ConnectCollection(this.Node.Parent);
            foreach (Connect item in InnerList)
            {
                if (((Connect)item).FromSheet == connectorId)
                    ret.Add(item);
            }
            return ret;
        }

        internal ConnectCollection GetConnectByToShapeID(long id)
        {
            ConnectCollection ret = new ConnectCollection(this.Node.Parent);
            foreach (Connect item in InnerList)
            {
                if (((Connect)item).ToSheet == id)
                    ret.Add(item);
            }
            return ret;
        }

        internal Connect GetConnectToByConnectorIDAndFromID(long connectorId,long from)
        {
            Connect ret = null;
            foreach (Connect item in InnerList)
            {
                if (((Connect)item).FromSheet == connectorId && item.ToSheet != from)
                    ret = item;
            }
            return ret;
        }

        internal Connect GetConnectBySheetID(Connect connect)
        {
            Connect ret = null;
            foreach (Connect item in InnerList)
            {
                if (item.ToSheet == connect.ToSheet
                    && item.FromSheet == connect.FromSheet
                    && item.FromCell == connect.FromCell)
                    ret = item;
            }
            return ret;
        }
        internal int GetConnectID(Connect connect)
        {
            int ret = -1;
            for (int i = 0; i < InnerList.Count; i++)
            {
                if (((Connect)InnerList[i]).Equals(connect))
                {
                    ret = i;
                }
            }
            return ret;
        }

        
#endregion

        #region Internal Class

        internal class ConnectCollectionNode : Node
        {
            #region Private fields
            private ConnectCollection m_obj;
            #endregion

            #region Public Constructors
            internal ConnectCollectionNode(ConnectCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ConnectCollectionNode(ConnectCollection obj)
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


        internal class ComparerConnect : IComparer<Connect>
        {

            #region IComparer Members

            public int Compare(Connect obj1, Connect obj2)
            {
                Connect connect1 = obj1 as Connect;
                Connect connect2 = obj2 as Connect;

                int ret = connect1.FromSheet.CompareTo(connect2.FromSheet);
                if(ret == 0)
                    ret = ((int)connect1.FromPart).CompareTo((int)connect2.FromPart);
                return ret;
            }

            #endregion
        }
#endregion

    }
}
