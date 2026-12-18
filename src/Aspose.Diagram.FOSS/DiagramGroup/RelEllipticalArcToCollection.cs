namespace Aspose.Diagram
{
	/// <summary>
	/// RelEllipticalArcTo  collection. 
	/// </summary>
    public class RelEllipticalArcToCollection : Collection<RelEllipticalArcTo>
	{
		#region Private fields
        private Node m_parent;

		#endregion

		#region Public Constructors 
        internal RelEllipticalArcToCollection(Node parent)
		{
            m_parent = parent;

		}
		#endregion

		#region Public methods
        

        /// <summary>
        /// Remove the RelEllipticalArcTo object from the collection.
        /// </summary>
        /// <param name="item"></param>
        internal void Remove(RelEllipticalArcTo item)
		{

            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal RelEllipticalArcTo GetEllipticalArcTo(int IX)
        {
            RelEllipticalArcTo ret = null;
            foreach (RelEllipticalArcTo ellipticalArcTo in InnerList)
            {
                if (ellipticalArcTo.IX == IX)
                {
                    ret = ellipticalArcTo;
                    break;
                }
            }
            return ret;
        }
		#endregion

	}
}
