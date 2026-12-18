namespace Aspose.Diagram.Themes
{
    internal class LineStyleLst : Collection<QkLn>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal LineStyleLst(Node parent)
        {
            m_Node = new LineStyleLstNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.LineStyleLst; }
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Add the line object in the collection.
        /// </summary>
        /// <param name="line"></param>
        /// <returns></returns>
        public new int Add(QkLn line)
		{
            line.Node.Parent = Node;
            this.InnerList.Add(line);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the line object from the collection.
        /// </summary>
        /// <param name="line"></param>
        public void Remove(QkLn line)
		{
            InnerList.Remove(line);
		}

        


        public QkLn GetLineByIX(int IX)
        {
            foreach (QkLn itemline in InnerList)
            {
                if (itemline.IX == IX)
                    return itemline;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class LineStyleLstNode : Node
        {
            #region Private fields
            private LineStyleLst m_obj;
            #endregion

            #region Public Constructors
            internal LineStyleLstNode(LineStyleLst obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineStyleLstNode(LineStyleLst obj)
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
