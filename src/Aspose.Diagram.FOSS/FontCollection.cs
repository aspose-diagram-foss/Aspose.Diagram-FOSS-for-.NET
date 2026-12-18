namespace Aspose.Diagram
{
	/// <summary>
	/// Contains a collection of Font elements. 
	/// </summary>
	public class FontCollection : Collection<Font>
	{

        #region Private Methods

        private Node m_Node;

        #endregion

		#region Public Constructors 

        internal FontCollection(Node parent)
		{
            m_Node = new FontCollectionNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public FontCollection() : this(null)
        {
        }

		#endregion

		#region Public methods

		/// <summary>
        /// Add the Font object in the collection.
		/// </summary>
        /// <param name="font"></param>
		/// <returns></returns>
        public new int Add(Font font)
		{
		    font.Node.Parent = Node;
            this.InnerList.Add(font);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Font object from the collection.
		/// </summary>
        /// <param name="font"></param>
        public void Remove(Font font)
		{
            InnerList.Remove(font);
		}

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"><see cref="System.Int32"/>The ID of the element within its parent element.</param>
        /// <returns><see cref="Aspose.Diagram.Font"/>Font.</returns>
        public Font GetFont(int ID)
        {
            Font ret = null;
            foreach (Font item in InnerList)
            {
                if (item.ID == ID)
                {
                    ret = item;
                    break;
                }
            }
            return ret;
        }

        internal Font GetFontByName(string name)
        {
            Font ret = null;
            foreach (Font item in InnerList)
            {
                if (item.Name == name)
                {
                    ret = item;
                    break;
                }
            }
            return ret;
        }

		#endregion

		#region Protected properties

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.FaceNames; }
        }

	    #endregion

        #region Internal Class

        internal class FontCollectionNode : Node
        {
            #region Private fields
            private FontCollection m_obj;
            #endregion

            #region Public Constructors
            internal FontCollectionNode(FontCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontCollectionNode(FontCollection obj)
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
