namespace Aspose.Diagram
{
    /// <summary>
	/// RelMoveTo collection. 
	/// </summary>
    public class RelMoveToCollection : Collection<RelMoveTo>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal RelMoveToCollection(Node parent)
        {
            m_parent = parent;
        }

        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the RelMoveTo object from the collection.
        /// </summary>
        /// <moveTom name="moveTo"></moveTom>
        internal void Remove(RelMoveTo item)
        {
            InnerList.Remove(item);           
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal RelMoveTo GetRelMoveTo(int IX)
        {
            RelMoveTo ret = null;
            foreach (RelMoveTo moveTo in InnerList)
            {
                if (moveTo.IX == IX)
                {
                    ret = moveTo;
                    break;
                }
            }
            return ret;
        }

        
        #endregion
    }
}
