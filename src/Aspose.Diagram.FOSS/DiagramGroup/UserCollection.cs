namespace Aspose.Diagram
{
    /// <summary>
    /// User collection. 
    /// </summary>
    public class UserCollection : Collection<User>
    {
        #region Private fields
        private Node m_parent;
        #endregion

        #region Public Constructors
        internal UserCollection(Node parent)
        {
            m_parent = parent;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the User object in the collection.
        /// </summary>
        /// <userm name="user"></userm>
        /// <returns></returns>
        public new int Add(User item)
        {
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the User object from the collection.
        /// </summary>
        /// <userm name="user"></userm>
        public void Remove(User item)
        {
            if (m_parent is Shape.ShapeNode)
            {
                Shape shape = ((Shape.ShapeNode)m_parent).Obj;
                if (shape.MasterShape != null)
                {
                   User user = shape.MasterShape.Users.GetUser(item.Name);
                   if (user != null)
                   {
                       item.Del = BOOL.True;
                       return;
                   }
                }
            }
            InnerList.Remove(item);
        }

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public User GetUser(string name)
        {
            User ret = null;
            foreach (User user in InnerList)
            {
                if (user.Name == name || user.NameU == name)
                {
                    ret = user;
                    break;
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public User GetUser(int ID)
        {
            User ret = null;
            foreach (User user in InnerList)
            {
                if(user.ID == ID)
                {
                    ret = user;
                    break;
                }            
            }
            return ret;
        }


        /// <summary>
        /// Determines whether an element with such NameU is in the collections.
        /// </summary>
        /// <param name="nameU">user name</param>
        /// <returns>true if exists, otherwise false</returns>
        internal bool ContainsNameU(string nameU)
        {
            bool result = false;
            foreach (User user in InnerList)
            {
                if (user.NameU == nameU)
                {
                    result = true;
                    break;
                }
            }
            return result;
        }

        /// <summary>
        /// Get user by name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal User GetUserByName(string name)
        {
            User ret = null;
            if (name != null && name != ShareConst.Empty)
            {
                foreach (User user in InnerList)
                {
                    if ((user.Name == name)
                        || (user.NameU == name))
                    {
                        ret = user;
                        break;
                    }
                }
            }
            return ret;
        }

        #endregion
    }
}
