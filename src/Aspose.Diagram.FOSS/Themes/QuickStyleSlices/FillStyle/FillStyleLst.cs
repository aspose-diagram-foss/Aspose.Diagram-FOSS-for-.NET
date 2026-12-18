namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Defines a set of fill styles that are used within a theme.
    /// </summary>
    internal class FillStyleLst : Collection<FillStyle>
    {
		#region Private fields
        private Node m_Node;
        private bool isBg;
		#endregion

		#region Public Constructors 
        internal FillStyleLst(Node parent)
        {
            m_Node = new FillStyleLstNode(this, parent);
        }
        internal FillStyleLst(Node parent, bool isBg)
        {
            this.isBg = isBg;
            m_Node = new FillStyleLstNode(this, parent);
        }
        #endregion

        #region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return isBg ? VsdxConst.Themes.BgFillStyleLst : VsdxConst.Themes.FillStyleLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the FillStyle object in the collection.
        /// </summary>
        /// <param name="fill"></param>
        /// <returns></returns>
        public new  int Add(FillStyle fill)
		{
            fill.Node.Parent = Node;
            this.InnerList.Add(fill);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the FillStyle object from the collection.
        /// </summary>
        /// <param name="fill"></param>
        public void Remove(FillStyle fill)
		{
            InnerList.Remove(fill);
		}

        

        public FillStyle GetFillStyleByIX(int IX)
        {
            foreach (FillStyle itemFill in InnerList)
            {
                if (itemFill.IX == IX)
                    return itemFill;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class FillStyleLstNode : Node
        {
            #region Private fields
            private FillStyleLst m_obj;
            #endregion

            #region Public Constructors
            internal FillStyleLstNode(FillStyleLst obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FillStyleLstNode(FillStyleLst obj)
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
