namespace Aspose.Diagram
{
	/// <summary>
	/// EventItem collection.
	/// </summary>
	public class EventItemCollection : Collection<EventItem>
	{
        #region Private Methods
        private Node m_Node;
        #endregion

		#region Public Constructors 
        internal EventItemCollection(Node parent)
		{
            m_Node = new EventItemCollectionNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public EventItemCollection() : this(null)
        {
        }
		#endregion

		#region Public properties

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.EventList; }
        }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the eventItem in the collection.
		/// </summary>
		/// <param name="eventItem"></param>
		/// <returns></returns>
		public new int Add(EventItem eventItem)
		{
		    eventItem.Node.Parent = Node;
            this.InnerList.Add(eventItem);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the eventItem from the collection.
		/// </summary>
		/// <param name="eventItem"></param>
		public void Remove(EventItem eventItem)
		{
            InnerList.Remove(eventItem);
		}

       
		#endregion

        #region Internal Class

        internal class EventItemCollectionNode : Node
        {
            #region Private fields
            private EventItemCollection m_obj;
            #endregion

            #region Public Constructors
            internal EventItemCollectionNode(EventItemCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EventItemCollectionNode(EventItemCollection obj)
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
