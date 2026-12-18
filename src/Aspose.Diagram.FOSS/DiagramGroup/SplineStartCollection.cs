namespace Aspose.Diagram
{
    /// <summary>
    /// SplineStart collection. 
    /// </summary>
    public class SplineStartCollection : Collection<SplineStart>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal SplineStartCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the SplineStart object from the collection.
        /// </summary>
        /// <splineStartm name="splineStart"></splineStartm>
        internal void Remove(SplineStart item)
        {

            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal SplineStart GetSplineStart(int IX)
        {
            SplineStart ret = null;
            foreach (SplineStart splineStart in InnerList)
            {
                if (splineStart.IX == IX)
                {
                    ret = splineStart;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
