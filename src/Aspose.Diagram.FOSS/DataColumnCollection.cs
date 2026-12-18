namespace Aspose.Diagram
{
	/// <summary>
	/// DataColumn collection.
	/// </summary>
	public class DataColumnCollection : Collection<DataColumn>
    {
        #region Private Fields

        private string m_SortColumn = ShareConst.Empty;
        private BOOL m_SortAsc = ShareConst.BoolDefault;
	    private Node m_Node;
        #endregion

        #region Public Constructors
        internal DataColumnCollection(Node parent)
        {
            m_Node = new DataColumnCollectionNode(this, parent);
        }
		#endregion

		#region Public properties
        /// <summary>
        /// The column on which to sort the data.
        /// </summary>
	    public string SortColumn
	    {
	        get { return m_SortColumn; }
	        set { m_SortColumn = value; }
	    }
        /// <summary>
        /// Whether to sort the SortColumn column in ascending (1) or descending (0) order.
        /// </summary>
	    public BOOL SortAsc
	    {
	        get { return m_SortAsc; }
	        set { m_SortAsc = value; }
	    }

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DataRecordSetConst.DataColumns; }
        }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the dataColumn in the collection.
		/// </summary>
		/// <param name="dataColumn"></param>
		/// <returns></returns>
		public new int Add(DataColumn dataColumn)
		{
		    dataColumn.Node.Parent = Node;
            this.InnerList.Add(dataColumn);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the dataColumn from the collection.
		/// </summary>
		/// <param name="dataColumn"></param>
		public void Remove(DataColumn dataColumn)
		{
            InnerList.Remove(dataColumn);
		}

       
		#endregion

        #region Internal Class

        internal class DataColumnCollectionNode : Node
        {
            #region Private fields
            private DataColumnCollection m_obj;
            #endregion

            #region Public Constructors
            internal DataColumnCollectionNode(DataColumnCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DataColumnCollectionNode(DataColumnCollection obj)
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
