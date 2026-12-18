namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies four distinct style scheme lists of four distinct dynamic theme variants in a dynamic theme.
    /// </summary>
    internal class VariationStyleSchemeLst : Collection<VariationStyleScheme>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal VariationStyleSchemeLst(Node parent)
        {
            m_Node = new VariationStyleSchemeLstNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.VariationStyleSchemeLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the VariationStyleScheme object in the collection.
        /// </summary>
        /// <param name="varScheme"></param>
        /// <returns></returns>
        public new int Add(VariationStyleScheme varScheme)
		{
            varScheme.Node.Parent = Node;
            this.InnerList.Add(varScheme);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the VariationStyleScheme object from the collection.
        /// </summary>
        /// <param name="varScheme"></param>
        public void Remove(VariationStyleScheme varScheme)
		{
            InnerList.Remove(varScheme);
		}

       


        public VariationStyleScheme GetVariationStyleSchemeByIX(int IX)
        {
            foreach (VariationStyleScheme itemVarScheme in InnerList)
            {
                if (itemVarScheme.IX == IX)
                    return itemVarScheme;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class VariationStyleSchemeLstNode : Node
        {
            #region Private fields
            private VariationStyleSchemeLst m_obj;
            #endregion

            #region Public Constructors
            internal VariationStyleSchemeLstNode(VariationStyleSchemeLst obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal VariationStyleSchemeLstNode(VariationStyleSchemeLst obj)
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
