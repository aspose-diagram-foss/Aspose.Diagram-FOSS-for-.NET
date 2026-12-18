namespace Aspose.Diagram
{
    /// <summary>
    /// SplineKnot collection. 
    /// </summary>
    public class SplineKnotCollection : Collection<SplineKnot>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal SplineKnotCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the SplineKnot object from the collection.
        /// </summary>
        /// <splineKnotm name="splineKnot"></splineKnotm>
        internal void Remove(SplineKnot item)
        {

            InnerList.Remove(item);
        }

       

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal SplineKnot GetSplineKnot(int IX)
        {
            SplineKnot ret = null;
            foreach (SplineKnot splineKnot in InnerList)
            {
                if (splineKnot.IX == IX)
                {
                    ret = splineKnot;
                    break;
                }
            }
            return ret;
        }
        #endregion
    }
}
