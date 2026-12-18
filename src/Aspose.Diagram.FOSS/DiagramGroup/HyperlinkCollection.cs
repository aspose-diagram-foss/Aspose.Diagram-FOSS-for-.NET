namespace Aspose.Diagram
{
	/// <summary>
	/// Hyperlink collection. 
	/// </summary>
    public class HyperlinkCollection : Collection<Hyperlink>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal HyperlinkCollection(Node parent)
		{
            m_parent = parent;
		}
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Hyperlink object in the collection.
		/// </summary>
        /// <hyperlinkm name="hyperlink"></hyperlinkm>
		/// <returns></returns>
        public new int Add(Hyperlink item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Hyperlink object from the collection.
		/// </summary>
        /// <hyperlinkm name="hyperlink"></hyperlinkm>
        public void Remove(Hyperlink item)
		{
            InnerList.Remove(item);
		}

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        internal Hyperlink GetHyperlink(int ID)
        {
            Hyperlink ret = null;
            foreach (Hyperlink hyperlink in InnerList)
            {
                if (hyperlink.ID == ID)
                {
                    ret = hyperlink;
                    break;
                }
            }
            return ret;
        }
        internal Hyperlink GetHyperlinkFromName(string name)
        {
            Hyperlink ret = null;
            foreach (Hyperlink item in InnerList)
            {
                if (item.Name == name)
                {
                    ret = item;
                    break;
                }
            }
            return ret;
        }
        #endregion

    }
}
