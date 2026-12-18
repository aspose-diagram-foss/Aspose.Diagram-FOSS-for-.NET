namespace Aspose.Diagram
{
    /// <summary>
    /// Prop collection. 
    /// </summary>
    public class PropCollection : Collection<Prop>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal PropCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Prop object in the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        /// <returns></returns>
        public new int Add(Prop item)
        {
            item.ID = this.Count+1;
            item.IX = this.Count;
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Prop object from the collection.
        /// </summary>
        /// <propm name="prop"></propm>
        public void Remove(Prop item)
        {
            InnerList.Remove(item);
        }

        
        internal Prop GetPropByName(string name)
        {
            for (int i = 0; i < InnerList.Count; i++)
            {
                Prop p = (Prop)InnerList[i];
                if ((p.Name.Length >0 && p.Name == name )||( p.NameU.Length >0 && p.NameU == name))
                    return p;
            }
            return null;
        }
              

        internal int GetPropIndex(Prop prop)
        {
            for (int i = 0; i < InnerList.Count; i++)
            {
                Prop p = (Prop)InnerList[i];
                if (p.ID == prop.ID)
                    return i;
            }
            return -1;
        }

        internal void SetProp(int index,Prop prop)
        {
            InnerList[index] = prop;
        }

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Prop GetProp(int ID)
        {
            Prop ret = null;
            foreach (Prop prop in InnerList)
            {
                if (prop.ID == ID)
                {
                    ret = prop;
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
        public Prop GetProp(string name)
        {
            Prop ret = null;
            foreach (Prop prop in InnerList)
            {
                if (prop.Name == name || prop.NameU == name)
                {
                    ret = prop;
                    break;
                }
            }

            return ret;
        }
        #endregion
    }
}
