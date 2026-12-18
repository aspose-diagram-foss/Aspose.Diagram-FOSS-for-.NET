namespace Aspose.Diagram
{
	/// <summary>
	/// ConnectionABCD collection. 
	/// </summary>
    public class ConnectionABCDCollection : Collection<ConnectionABCD>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal ConnectionABCDCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add the ConnectionABCD object in the collection.
		/// </summary>
        /// <connectionABCDm name="connectionABCD"></connectionABCDm>
		/// <returns></returns>
        public new int Add(ConnectionABCD item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the ConnectionABCD object from the collection.
		/// </summary>
        /// <connectionABCDm name="connectionABCD"></connectionABCDm>
        public void Remove(ConnectionABCD item)
		{
            InnerList.Remove(item);
		}

        
		#endregion

	}
}
