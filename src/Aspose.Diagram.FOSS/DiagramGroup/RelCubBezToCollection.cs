namespace Aspose.Diagram
{
    /// <summary>
    /// RelCubBezTo collection. 
    /// </summary>
    public class RelCubBezToCollection : Collection<RelCubBezTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal RelCubBezToCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
       

        /// <summary>
        /// Remove the RelCubBezTo object from the collection.
        /// </summary>
        /// <splineStartm name="splineStart"></splineStartm>
        internal void Remove(RelCubBezTo item)
        {

            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal RelCubBezTo GetRelCubBezTo(int IX)
        {
            RelCubBezTo ret = null;
            foreach (RelCubBezTo relCubBezTo in InnerList)
            {
                if (relCubBezTo.IX == IX)
                {
                    ret = relCubBezTo;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
