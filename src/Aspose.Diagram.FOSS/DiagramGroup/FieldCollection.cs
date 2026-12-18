namespace Aspose.Diagram
{
	/// <summary>
	/// Field collection. 
	/// </summary>
    public class FieldCollection : Collection<Field>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal FieldCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Field object in the collection.
		/// </summary>
        /// <fieldm name="field"></fieldm>
		/// <returns></returns>
        public new int Add(Field item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Field object from the collection.
		/// </summary>
        /// <fieldm name="field"></fieldm>
        public void Remove(Field item)
		{
            InnerList.Remove(item);
		}

        
        internal Field  GetFieldByIx(int ix)
        {
            for (int i = 0; i < this.Count; i++)
            {
                Field fld = (Field)InnerList[i];
                if (fld.IX == ix)
                {
                    return fld;
                }
            }
            return null;
        }
        internal Field GetField(int IX)
        {
            Field ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

		#endregion

	}
}
