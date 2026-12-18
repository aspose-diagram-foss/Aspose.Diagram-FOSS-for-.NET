namespace Aspose.Diagram
{
    /// <summary>
    /// RelQuadBezTo collection. 
    /// </summary>
    public class RelQuadBezToCollection : Collection<RelQuadBezTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal RelQuadBezToCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the RelQuadBezTo object from the collection.
        /// </summary>
        /// <splineStartm name="splineStart"></splineStartm>
        internal void Remove(RelQuadBezTo item)
        {

            InnerList.Remove(item);
        }

       

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal RelQuadBezTo GetRelQuadBezTo(int IX)
        {
            RelQuadBezTo ret = null;
            foreach (RelQuadBezTo relQuadBezTo in InnerList)
            {
                if (relQuadBezTo.IX == IX)
                {
                    ret = relQuadBezTo;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
