namespace Aspose.Diagram
{
    /// <summary>
    /// Annotation collection. 
    /// </summary>
    public class AnnotationCollection : Collection<Annotation>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal AnnotationCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Annotation object in the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        /// <returns></returns>
        public new int Add(Annotation item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Annotation object from the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        public void Remove(Annotation item)
        {
            InnerList.Remove(item);
        }

        #endregion
    }
}
