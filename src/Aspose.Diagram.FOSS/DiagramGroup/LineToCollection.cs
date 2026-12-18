namespace Aspose.Diagram
{
    /// <summary>
    /// LineTo collection. 
    /// </summary>
    public class LineToCollection : Collection<LineTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal LineToCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the LineTo object from the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        internal void Remove(LineTo item)
        {

            InnerList.Remove(item);
        }

       

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal LineTo GetLineTo(int IX)
        {
            LineTo ret = null;
            foreach (LineTo lineTo in InnerList)
            {
                if (lineTo.IX == IX)
                {
                    ret = lineTo;
                    break;
                }
            }
            return ret;
        }
        #endregion
	}
}
