namespace Aspose.Diagram
{
    /// <summary>
    /// Scratch collection. 
    /// </summary>
    public class ScratchCollection : Collection<Scratch>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal ScratchCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Scratch object in the collection.
        /// </summary>
        /// <scratchm name="scratch"></scratchm>
        /// <returns></returns>
        public new int Add(Scratch item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Scratch object from the collection.
        /// </summary>
        /// <scratchm name="scratch"></scratchm>
        public void Remove(Scratch item)
        {
            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Scratch GetScratch(int IX)
        {
            Scratch ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }
        #endregion
    }
}
