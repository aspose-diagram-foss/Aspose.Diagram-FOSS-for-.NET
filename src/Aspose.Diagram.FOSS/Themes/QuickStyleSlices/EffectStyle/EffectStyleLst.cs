namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Contains the list of EffectStyle objects.
    /// </summary>
    internal class EffectStyleLst : Collection<EffectStyle>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal EffectStyleLst(Node parent)
        {
            m_Node = new EffectStyleLstNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.EffectStyleLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the EffectStyle object in the collection.
        /// </summary>
        /// <param name="style"></param>
        /// <returns></returns>
        public new int Add(EffectStyle style)
		{
            style.Node.Parent = Node;
            this.InnerList.Add(style);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the EffectStyle object from the collection.
        /// </summary>
        /// <param name="style"></param>
        public void Remove(EffectStyle style)
		{
            InnerList.Remove(style);
		}

        

        public EffectStyle GetEffectStyleByIX(int IX)
        {
            foreach (EffectStyle itemStyle in InnerList)
            {
                if (itemStyle.IX == IX)
                    return itemStyle;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class EffectStyleLstNode : Node
        {
            #region Private fields
            private EffectStyleLst m_obj;
            #endregion

            #region Public Constructors
            internal EffectStyleLstNode(EffectStyleLst obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EffectStyleLstNode(EffectStyleLst obj)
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
