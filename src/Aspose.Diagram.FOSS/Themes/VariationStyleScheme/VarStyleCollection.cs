namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Contains list of VarStyle objects.
    /// </summary>
    internal class VarStyleCollection : Collection<VarStyle>
    {
        private Node m_Node;

		#region Public Constructors 
        internal VarStyleCollection(Node parent)
        {
            m_Node = parent;
        }

	    #endregion


		#region Public methods
		/// <summary>
        /// Add the varStyle object in the collection.
		/// </summary>
        public new int Add(VarStyle varStyle)
		{
            varStyle.Node.Parent = m_Node;
            this.InnerList.Add(varStyle);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the varStyle object from the collection.
		/// </summary>
        public void Remove(VarStyle varStyle)
		{
            InnerList.Remove(varStyle);
		}

       

        public VarStyle GetVarStyleByIX(int IX)
        {
            foreach (VarStyle itemVarStyle in InnerList)
            {
                if (itemVarStyle.IX == IX)
                    return itemVarStyle;
            }
            return null;    
        }
        
        #endregion

     }
}
