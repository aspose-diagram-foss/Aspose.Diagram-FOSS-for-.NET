namespace Aspose.Diagram
{
	/// <summary>
	/// ArcTo collection. 
	/// </summary>
    public class ArcToCollection : Collection<ArcTo>
	{
		#region Private fields

	    private Node m_parent;

		#endregion

		#region Public Constructors 
        internal ArcToCollection(Node parent)
        {
            m_parent = parent;

        }
		#endregion

		#region Public methods


		/// <summary>
        /// Remove the ArcTo object from the collection.
		/// </summary>
        /// <arcTom name="arcTo"></arcTom>
        internal void Remove(ArcTo item)
		{

            InnerList.Remove(item);
		}


        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal ArcTo GetArcTo(int IX)
        {
            ArcTo ret = null;
            foreach (ArcTo arcTo in InnerList)
            {
                if (arcTo.IX == IX)
                {
                    ret = arcTo;
                    break;
                }
            }
            return ret;
        }
		#endregion

	}
}
