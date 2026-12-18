namespace Aspose.Diagram
{
    /// <summary>
    /// Reviewer collection. 
    /// </summary>
    public class ReviewerCollection : Collection<Reviewer>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal ReviewerCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Reviewer object in the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        /// <returns></returns>
        public new int Add(Reviewer item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Reviewer object from the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        public void Remove(Reviewer item)
        {
            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Reviewer GetReviewer(int ID)
        {
            Reviewer ret = null;
            foreach (Reviewer r in InnerList)
            {
                if (r.ReviewerID.Value == ID)
                {
                    ret = r;
                    break;
                }
            }

            return ret;
        }


        /// <summary>
        /// Gets the element at the specified name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Reviewer GetReviewer(string name)
        {
            Reviewer ret = null;
            foreach (Reviewer r in InnerList)
            {
                if (r.Name.Value == name)
                {
                    ret = r;
                    break;
                }
            }

            return ret;
        }

        #endregion
    }
}
