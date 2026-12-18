namespace Aspose.Diagram
{
	/// <summary>
	/// Para collection. 
	/// </summary>
    public class ParaCollection : Collection<Para>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal ParaCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Para object in the collection.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public new int Add(Para item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Para object from the collection.
        /// </summary>
        /// <param name="item"></param>
        public void Remove(Para item)
        {
            InnerList.Remove(item);
        }


        /// <summary>
        /// Gets the element at the specified index IX. Returns Null if the element is not exist.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        public Para GetPara(int IX)
        {
            Para ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Para GetParaByIX(int IX)
        {
            Para ret = null;
            foreach (Para itemPara in InnerList)
            {
                if (itemPara.IX == IX)
                {
                    ret = itemPara;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
