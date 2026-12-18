namespace Aspose.Diagram.Themes
{
    internal class LineStyleCollection : Collection<LineStyle>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal LineStyleCollection(Node parent)
        {
            m_Node = new LineStyleCollectionNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal virtual string NodeName
        {
            get { return m_Node.NodeName; }
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the LineStyle object in the collection.
		/// </summary>
        /// <param name="lineStyle"></param>
		/// <returns></returns>
        public new int Add(LineStyle lineStyle)
		{
            lineStyle.Node.Parent = Node;
            this.InnerList.Add(lineStyle);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the LineStyle object from the collection.
		/// </summary>
        /// <param name="lineStyle"></param>
        public void Remove(LineStyle lineStyle)
		{
            InnerList.Remove(lineStyle);
		}



        public LineStyle GetFontPropsByIX(int IX)
        {
            foreach (LineStyle itemLineStyle in InnerList)
            {
                if (itemLineStyle.IX == IX)
                    return itemLineStyle;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class LineStyleCollectionNode : Node
        {
            #region Private fields
            private LineStyleCollection m_obj;
            #endregion

            #region Public Constructors
            internal LineStyleCollectionNode(LineStyleCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineStyleCollectionNode(LineStyleCollection obj)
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
