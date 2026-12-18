namespace Aspose.Diagram
{
    /// <summary>
    /// RelLineTo collection. 
    /// </summary>
    public class RelLineToCollection : Collection<RelLineTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal RelLineToCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        
        /// <summary>
        /// Remove the RelLineTo object from the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        internal void Remove(RelLineTo item)
        {

            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal RelLineTo GetLineTo(int IX)
        {
            RelLineTo ret = null;
            foreach (RelLineTo lineTo in InnerList)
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
