namespace Aspose.Diagram.Themes
{
	/// <summary>
    /// Defines a major and minor font which is used in the font scheme.
	/// </summary>
	internal class TextFontCollection : Collection<TextFont>
	{
		#region Private fields
        protected Node m_Node;
        protected string m_Latin;
        protected string m_Ea;
        protected string m_Cs;
		#endregion

		#region Public Constructors 
        internal TextFontCollection(Node parent)
        {
            m_Node = new TextFontCollectionNode(this, parent);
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
        /// Remove the VariationClrScheme object from the collection.
        /// </summary>
        /// <param name="font"></param>
        public void Remove(TextFont font)
		{
            InnerList.Remove(font);
		}

        

        public string Latin
        {
            get { return m_Latin; }
            set { m_Latin = value; }
        }

        public string Ea
        {
            get { return m_Ea; }
            set { m_Ea = value; }
        }

        public string Cs
        {
            get { return m_Cs; }
            set { m_Cs = value; }
        }

        #region Internal Class

        internal class TextFontCollectionNode : Node
        {
            #region Private fields
            private TextFontCollection m_obj;
            #endregion

            #region Public Constructors
            internal TextFontCollectionNode(TextFontCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TextFontCollectionNode(TextFontCollection obj)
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
