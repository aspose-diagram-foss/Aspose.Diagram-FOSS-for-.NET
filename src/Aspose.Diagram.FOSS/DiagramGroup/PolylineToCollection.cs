namespace Aspose.Diagram
{
    /// <summary>
    /// PolylineTo collection. 
    /// </summary>
    public class PolylineToCollection : Collection<PolylineTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal PolylineToCollection(Node parent)
        {
            m_parent = parent;
 
        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the PolylineTo object from the collection.
        /// </summary>
        /// <polylineTom name="polylineTo"></polylineTom>
        internal void Remove(PolylineTo item)
        {

            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal PolylineTo GetPolylineTo(int IX)
        {
            PolylineTo ret = null;
            foreach (PolylineTo polylineTo in InnerList)
            {
                if (polylineTo.IX == IX)
                {
                    ret = polylineTo;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
