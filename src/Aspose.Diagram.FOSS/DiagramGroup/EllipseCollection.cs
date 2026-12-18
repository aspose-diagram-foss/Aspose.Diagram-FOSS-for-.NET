namespace Aspose.Diagram
{
	/// <summary>
	/// Ellipse collection. 
	/// </summary>
    public class EllipseCollection : Collection<Ellipse>
	{
		#region Private fields
        private Node m_parent;

		#endregion

		#region Public Constructors 
        internal EllipseCollection(Node parent)
		{
            m_parent = parent;


		}
		#endregion

		#region Public methods
		

		/// <summary>
        /// Remove the Ellipse object from the collection.
		/// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        internal void Remove(Ellipse item)
		{

            InnerList.Remove(item);
		}

       

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Ellipse GetEllipse(int IX)
        {
            Ellipse ret = null;
            foreach (Ellipse ellipse in InnerList)
            {
                if (ellipse.IX == IX)
                {
                    ret = ellipse;
                    break;
                }
            }
            return ret;
        }
		#endregion

	}
}
