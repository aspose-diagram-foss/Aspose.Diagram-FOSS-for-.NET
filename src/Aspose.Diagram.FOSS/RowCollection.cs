namespace Aspose.Diagram
{
	/// <summary>
	/// Row collection.
	/// </summary>
	public class RowCollection : Collection<Row>
	{
        #region Private Methods
        private Node m_parent;
        #endregion

		#region Public Constructors 
        internal RowCollection(Node parent)
		{
		    m_parent = parent;
		}
		#endregion


		#region Public methods
		/// <summary>
		/// Add the row in the collection.
		/// </summary>
		/// <param name="row"></param>
		/// <returns></returns>
		public new int Add(Row row)
		{
		    row.Node.Parent = m_parent;
            this.InnerList.Add(row);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the row from the collection.
		/// </summary>
		/// <param name="row"></param>
		public void Remove(Row row)
		{
            InnerList.Remove(row);
		}

        
		#endregion

	}
}
