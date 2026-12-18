namespace Aspose.Diagram
{
	/// <summary>
	/// EllipticalArcTo  collection. 
	/// </summary>
    public class EllipticalArcToCollection : Collection<EllipticalArcTo>
	{
		#region Private fields
        private Node m_parent;

		#endregion

		#region Public Constructors 
        internal EllipticalArcToCollection(Node parent)
		{
            m_parent = parent;

		}
		#endregion

		#region Public methods
        

        /// <summary>
        /// Remove the EllipticalArcTo object from the collection.
        /// </summary>
        /// <param name="item"></param>
        internal void Remove(EllipticalArcTo item)
		{

            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal EllipticalArcTo GetEllipticalArcTo(int IX)
        {
            EllipticalArcTo ret = null;
            foreach (EllipticalArcTo ellipticalArcTo in InnerList)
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
