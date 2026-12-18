namespace Aspose.Diagram
{
	/// <summary>
	/// NURBSTo collection. 
	/// </summary>
    public class NURBSToCollection : Collection<NURBSTo>
    {
        #region Private fields
        private Node m_parent;

        #endregion

        #region Public Constructors
        internal NURBSToCollection(Node parent)
        {
            m_parent = parent;

        }
        #endregion

        #region Public methods
        

        /// <summary>
        /// Remove the NURBSTo object from the collection.
        /// </summary>
        /// <nurbstom name="nurbsto"></nurbstom>
        internal void Remove(NURBSTo item)
        {
            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified index of the element. Index can start from 1.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal NURBSTo GetNURBSTo(int IX)
        {
            NURBSTo ret = null;
            foreach (NURBSTo nurbsTo in InnerList)
            {
                if (nurbsTo.IX == IX)
                {
                    ret = nurbsTo;
                    break;
                }
            }
            return ret;
        }


        #endregion
    }
}
