namespace Aspose.Diagram
{
	/// <summary>
	/// Window collection.
	/// </summary>
	public class WindowCollection : Collection<Window>
	{
        #region Private Fields
        private Node m_Node;
        private int m_ClientWidth = ShareConst.IntDefault;
        private int m_ClientHeight = ShareConst.IntDefault;


        #endregion

		#region Public Constructors 
		internal WindowCollection(Node parent)
		{
            m_Node = new WindowCollectionNode(this, parent);
		}
		#endregion

		#region Public properties

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.Windows; }
        }
        /// <summary>
        /// Optional int.
        /// </summary>
	    public int ClientWidth
	    {
	        get { return m_ClientWidth; }
	        set { m_ClientWidth = value; }
	    }
        /// <summary>
        /// Optional int.
        /// </summary>
	    public int ClientHeight
	    {
	        get { return m_ClientHeight; }
	        set { m_ClientHeight = value; }
	    }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the window in the collection.
		/// </summary>
		/// <param name="window"></param>
		/// <returns></returns>
		public new  int Add(Window window)
		{
		    window.Node.Parent = Node;
            this.InnerList.Add(window);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the window from the collection.
		/// </summary>
		/// <param name="window"></param>
		public void Remove(Window window)
		{
            InnerList.Remove(window);
		}

        
		#endregion

        #region Internal Class

        internal class WindowCollectionNode : Node
        {
            #region Private fields
            private WindowCollection m_obj;
            #endregion

            #region Public Constructors
            internal WindowCollectionNode(WindowCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal WindowCollectionNode(WindowCollection obj)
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
