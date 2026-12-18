namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Defines a set of gs(GradientStop) that are used within a gradFill.
    /// </summary>
    internal class GsLst : Collection<Gs>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal GsLst(Node parent)
        {
            m_Node = new GsLstNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.GsLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the Gs object in the collection.
        /// </summary>
        /// <param name="fill"></param>
        /// <returns></returns>
        public new int Add(Gs fill)
		{
            fill.Node.Parent = Node;
            this.InnerList.Add(fill);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Gs object from the collection.
        /// </summary>
        /// <param name="fill"></param>
        public void Remove(Gs fill)
		{
            InnerList.Remove(fill);
		}

       

        #endregion

        #region Internal Class

        internal class GsLstNode : Node
        {
            #region Private fields
            private GsLst m_obj;
            #endregion

            #region Public Constructors
            internal GsLstNode(GsLst obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GsLstNode(GsLst obj)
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
