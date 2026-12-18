namespace Aspose.Diagram
{
	/// <summary>
	/// Char collection. 
	/// </summary>
    public class CharCollection : Collection <Char>
	{
		#region Private fields

	    private Node m_parent;
		#endregion

		#region Public Constructors 
        internal CharCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Char object in the collection.
		/// </summary>
        /// <param name="item"></param>
		/// <returns></returns>
        public new int Add(Char item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Char object from the collection.
		/// </summary>
        /// <param name="item"></param>
        public void Remove(Char item)
		{
            InnerList.Remove(item);
		}


        /// <summary>
        /// Gets the element at the specified IX.
        /// </summary>
        /// <param name="IX"><see cref="System.Int32"/>The zero-based index of the element within its parent element.</param>
        /// <returns><see cref="Aspose.Diagram.Char"/>Char.</returns>
        public Char GetChar(int IX)
        {
            Char ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Char GetCharByIX(int IX)
        {
            Char ret = null;
            foreach (Char itemChar in InnerList)
            {
                if (itemChar.IX == IX)
                {
                    ret = itemChar;
                    break;
                }
            }
            return ret;
        }

		#endregion

	}
}
