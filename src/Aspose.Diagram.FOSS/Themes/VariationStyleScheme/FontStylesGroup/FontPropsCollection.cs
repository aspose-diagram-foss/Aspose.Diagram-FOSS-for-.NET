namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Contains list of FontProps.
    /// </summary>
    internal class FontPropsCollection : Collection<FontProps>
    {
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal FontPropsCollection(Node parent)
        {
            m_Node = new FontPropsCollectionNode(this, parent);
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
        /// Add the FontProps object in the collection.
		/// </summary>
        /// <param name="fontProps"></param>
		/// <returns></returns>
        public new int Add(FontProps fontProps)
		{
            fontProps.Node.Parent = Node;
            this.InnerList.Add(fontProps);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the FontProps object from the collection.
		/// </summary>
        /// <param name="fontProps"></param>
        public void Remove(FontProps fontProps)
		{
            InnerList.Remove(fontProps);
		}

       


        public FontProps GetFontPropsByIX(int IX)
        {
            foreach (FontProps itemFontProp in InnerList)
            {
                if (itemFontProp.IX == IX)
                    return itemFontProp;
            }
            return null;    
        }
        
        #endregion

        #region Internal Class

        internal class FontPropsCollectionNode : Node
        {
            #region Private fields
            private FontPropsCollection m_obj;
            #endregion

            #region Public Constructors
            internal FontPropsCollectionNode(FontPropsCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontPropsCollectionNode(FontPropsCollection obj)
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
