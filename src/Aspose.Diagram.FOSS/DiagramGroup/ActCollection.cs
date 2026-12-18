namespace Aspose.Diagram
{
	/// <summary>
	/// Act collection. 
	/// </summary>
    public class ActCollection : Collection<Act>
	{
		#region Private fields
        private Node m_parent;
		#endregion

		#region Public Constructors 
        internal ActCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Act object in the collection.
        /// </summary>
        /// <actm name="act"></actm>
        /// <returns></returns>
        public new int Add(Act item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Act object from the collection.
        /// </summary>
        /// <actm name="act"></actm>
        public void Remove(Act item)
		{
            InnerList.Remove(item);
		}

        /// <summary>
        /// Gets the element at the specified index.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        //public Act this[int index]
        //{
        //    get { return (Act)List[index]; }
        //}

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Act GetAct(int ID)
        {
            Act ret = null;
            foreach (Act act in InnerList)
            {
                if (act.ID == ID)
                {
                    ret = act;
                    break;
                }
            }
            return ret;
        }

        internal Act GetActFromName(string name)
        {
            Act ret = null;
            foreach (Act act in InnerList)
            {
                if (act.Name == name)
                {
                    ret = act;
                    break;
                }
            }
            return ret;
        }
        #endregion

    }
}
