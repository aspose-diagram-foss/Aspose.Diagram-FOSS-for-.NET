namespace Aspose.Diagram.Themes
{
	/// <summary>
	/// Contains the list of VariationClrScheme.
	/// </summary>
	internal class VariationColorSchemeCollection : Collection<VariationColorScheme>
	{
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal VariationColorSchemeCollection(Node parent)
        {
            m_Node = new VariationColorSchemeCollectionNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.VariationClrSchemeLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the VariationClrScheme object in the collection.
        /// </summary>
        /// <param name="scheme"></param>
        /// <returns></returns>
        public new int Add(VariationColorScheme scheme)
		{
            scheme.Node.Parent = Node;
            this.InnerList.Add(scheme);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the VariationClrScheme object from the collection.
        /// </summary>
        /// <param name="sheme"></param>
        public void Remove(VariationColorScheme sheme)
		{
            InnerList.Remove(sheme);
		}

        


        #region Internal Class

        internal class VariationColorSchemeCollectionNode : Node
        {
            #region Private fields
            private VariationColorSchemeCollection m_obj;
            #endregion

            #region Public Constructors
            internal VariationColorSchemeCollectionNode(VariationColorSchemeCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal VariationColorSchemeCollectionNode(VariationColorSchemeCollection obj)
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
        
		#endregion

    }
}
