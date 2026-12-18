namespace Aspose.Diagram
{
	/// <summary>
	/// Layer collection. 
	/// </summary>
    public class LayerCollection : Collection<Layer>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal LayerCollection(Node parent)
        {
            m_parent = parent;
		}
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Layer object in the collection.
		/// </summary>
        /// <layerm name="layer"></layerm>
		/// <returns></returns>
        public new int Add(Layer item)
		{
            item.Node.Parent = m_parent;
            item.IX = this.Count;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Layer object from the collection.
		/// </summary>
        /// <layerm name="layer"></layerm>
        public void Remove(Layer item)
		{
            InnerList.Remove(item);
		}

        
		#endregion

	}
}
