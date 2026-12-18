namespace Aspose.Diagram
{
	/// <summary>
	/// Connection collection. 
	/// </summary>
    public class ConnectionCollection : Collection<Connection>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal ConnectionCollection(Node parent)
		{
            m_parent = parent;
		}
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Connection object in the collection.
		/// </summary>
        /// <connectionm name="connection"></connectionm>
		/// <returns></returns>
        public new int Add(Connection item)
		{
            item.Node.Parent = m_parent;
            if(item.IX == ShareConst.IntDefault)
            {
                item.IX = this.Count;
            }
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Connection object from the collection.
		/// </summary>
        /// <connectionm name="item"></connectionm>
        public void Remove(Connection item)
		{
            InnerList.Remove(item);
		}

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        internal Connection GetConnectionFromID(int ID)
        {
            Connection ret = null;
            foreach (Connection connection in InnerList)
            {
                if (connection.ID == ID)
                {
                    ret = connection;
                    break;
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified index IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Connection GetConnection(int IX)
        {
            Connection ret = null;
            foreach (Connection connection in InnerList)
            {
                if (connection.IX == IX)
                {
                    ret = connection;
                    break;
                }
            }
            return ret;
        }
        /// <summary>
        /// Gets the element at the specified name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal Connection GetConnectionFromName(string name)
        {
            Connection ret = null;
            foreach (Connection connection in InnerList)
            {
                //net51609 master4 
                //<Connection Name='U04R' NameU='U05R' ID='12'>
                //<Connection Name='U05R' NameU='Row_14' ID='14'>
                if (connection.Name == name)
                {
                    ret = connection;
                    break;
                }
                if (connection.Name.Length == 0)
                {
                    if (connection.NameU == name)
                    {
                        ret = connection;
                        break;
                    }
                }
            }
            return ret;
        }
        

		#endregion

	}
}
