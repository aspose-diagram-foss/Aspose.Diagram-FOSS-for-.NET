namespace Aspose.Diagram
{
	/// <summary>
	/// Control collection. 
	/// </summary>
    public class ControlCollection : Collection<Control>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal ControlCollection(Node parent)
        {
            m_parent = parent;
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add the Control object in the collection.
		/// </summary>
        /// <controlm name="control"></controlm>
		/// <returns></returns>
        public new int Add(Control item)
		{
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Control object from the collection.
		/// </summary>
        /// <controlm name="control"></controlm>
        public void Remove(Control item)
		{
            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified index IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        public Control GetControl(int IX)
        {
            Control ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Control GetControlFromId(int ID)
        {
            Control ret = null;
            foreach (Control control in InnerList)
            {
                if (control.ID == ID)
                {
                    ret = control;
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
        public Control GetControlFromName(string name)
        {
            Control ret = null;
            foreach (Control control in InnerList)
            {
                if (control.Name == name)
                {
                    ret = control;
                    break;
                }
            }
            return ret;
        }


		#endregion

	}
}
