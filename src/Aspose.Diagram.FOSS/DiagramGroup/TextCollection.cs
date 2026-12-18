namespace Aspose.Diagram
{
	/// <summary>
    /// Contains the text of a shape. Each item is text with character, paragraph and tabs properties.
	/// </summary>
	public class TextCollection : Collection<Text>
	{
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal TextCollection(Node parent)
        {
            m_Node = new TextCollectionNode(this, parent);
		}

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.TextConst.Text; }
        }

        
        /// <summary>
        /// Add the Text object in the collection.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public new int Add(Text item)
        {
            item.Node.Parent = Node;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Text object from the collection.
        /// </summary>
        /// <param name="item"></param>
        public void Remove(Text item)
        {
            InnerList.Remove(item);
        }

        
		#endregion

		#region Protected properties
		#endregion

		#region Protected methods
		#endregion

		#region Private methods
		#endregion

        #region Internal Class

        internal class TextCollectionNode : Node
        {
            #region Private fields
            private TextCollection m_obj;
            #endregion

            #region Public Constructors
            internal TextCollectionNode(TextCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TextCollectionNode(TextCollection obj)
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
