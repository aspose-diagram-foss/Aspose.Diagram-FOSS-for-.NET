namespace Aspose.Diagram
{
	/// <summary>
	/// MasterShortcut collection. 
	/// </summary>
    public class MasterShortcutCollection : Collection<MasterShortcut>
	{
        #region Private fields
        private Node m_parent;
        #endregion

		#region Public Constructors 
        internal MasterShortcutCollection(Node parent)
        {
            m_parent = parent;
        }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the Master object in the collection.
		/// </summary>
        /// <param name="masterShortcut"></param>
		/// <returns></returns>
        public new int Add(MasterShortcut masterShortcut)
		{
		    masterShortcut.Node.Parent = m_parent;
            this.InnerList.Add(masterShortcut);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the MasterShortcut object from the collection.
		/// </summary>
        /// <param name="masterShortcut"></param>
        public void Remove(MasterShortcut masterShortcut)
		{
            InnerList.Remove(masterShortcut);
		}

        
		#endregion

	}
}
