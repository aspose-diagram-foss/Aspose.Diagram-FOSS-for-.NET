namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Collection of FillProps.
    /// </summary>
    internal class FillStylesCollection : Collection<FillProps>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal FillStylesCollection(Node parent)
        {
            m_Node = new FillStylesCollectionNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.FillStyles; }
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the SolidFill object in the collection.
		/// </summary>
        /// <param name="fillProps"></param>
		/// <returns></returns>
        public new int Add(FillProps fillProps)
		{
            fillProps.Node.Parent = Node;
            this.InnerList.Add(fillProps);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the SolidFill object from the collection.
		/// </summary>
        /// <param name="fillProps"></param>
        public void Remove(FillProps fillProps)
		{
            InnerList.Remove(fillProps);
		}

        


        public FillProps GetFillPropsByIX(int IX)
        {
            foreach (FillProps itemFill in InnerList)
            {
                if (itemFill.IX == IX)
                    return itemFill;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class FillStylesCollectionNode : Node
        {
            #region Private fields
            private FillStylesCollection m_obj;
            #endregion

            #region Public Constructors
            internal FillStylesCollectionNode(FillStylesCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FillStylesCollectionNode(FillStylesCollection obj)
                : this(obj, null)
            {
            }

            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion
        }
        #endregion
    }
}
