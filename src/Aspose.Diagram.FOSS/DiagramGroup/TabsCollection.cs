namespace Aspose.Diagram
{
	/// <summary>
	/// Contains a collection of TabCollection elements
	/// </summary>
    public class TabsCollection : Collection<TabCollection>
	{
		#region Private fields

	    private Node m_parent;
		#endregion

		#region Public Constructors 
        internal TabsCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the Tab object in the collection.
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		public new int Add(TabCollection item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Tab object from the collection.
		/// </summary>
		/// <param name="item"></param>
        public void Remove(TabCollection item)
		{
            InnerList.Remove(item);
		}

       

        /// <summary>
        /// Gets the element at the specified inddex IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal TabCollection GetTabCollection(int IX)
        {
            TabCollection ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified IX.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        internal TabCollection GetTabsByIX(int IX)
        {
            TabCollection ret = null;
            foreach (TabCollection itemTabs in InnerList)
            {
                if (itemTabs.IX == IX)
                {
                    ret = itemTabs;
                    break;
                }
            }
            return ret;
        }

		#endregion

		#region Protected properties


	    #endregion

    }
}
