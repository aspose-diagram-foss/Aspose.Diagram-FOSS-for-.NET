namespace Aspose.Diagram
{
    /// <summary>
    /// SmartTagDef collection. 
    /// </summary>
    public class SmartTagDefCollection : Collection<SmartTagDef>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal SmartTagDefCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the SmartTagDef object in the collection.
        /// </summary>
        /// <smartTagDefm name="smartTagDef"></smartTagDefm>
        /// <returns></returns>
        public new int Add(SmartTagDef item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the SmartTagDef object from the collection.
        /// </summary>
        /// <smartTagDefm name="smartTagDef"></smartTagDefm>
        public void Remove(SmartTagDef item)
        {
            InnerList.Remove(item);
        }

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        internal SmartTagDef GetSmartTagDef(int ID)
        {
            SmartTagDef ret = null;
            foreach (SmartTagDef smartTagDef in InnerList)
            {
                if (smartTagDef.ID == ID)
                {
                    ret = smartTagDef;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
