namespace Aspose.Diagram
{
	/// <summary>
	/// InfiniteLine collection. 
	/// </summary>
    public class InfiniteLineCollection : Collection<InfiniteLine>
	{
		#region Private fields
        private Node m_parent;

		#endregion

		#region Public Constructors 
        internal InfiniteLineCollection(Node parent)
		{
            m_parent = parent;

		}
		#endregion

		#region Public methods
		

		/// <summary>
        /// Remove the InfiniteLine object from the collection.
		/// </summary>
        /// <infiniteLinem name="infiniteLine"></infiniteLinem>
        internal void Remove(InfiniteLine item)
        {

            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal InfiniteLine GetInfiniteLine(int IX)
        {
            InfiniteLine ret = null;
            foreach (InfiniteLine infiniteLine in InnerList)
            {
                if (infiniteLine.IX == IX)
                {
                    ret = infiniteLine;
                    break;
                }
            }
            return ret;
        }
		#endregion

	}
}
