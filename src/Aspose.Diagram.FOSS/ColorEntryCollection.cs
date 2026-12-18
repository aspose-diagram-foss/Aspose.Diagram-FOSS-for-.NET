namespace Aspose.Diagram
{
	/// <summary>
	/// Contains the document's color table. Each document contains a single color table, 
    /// which lists the 24 standard colors that are available for application to objects 
    /// such as shapes, text, and layers in the document.
	/// </summary>
	public class ColorEntryCollection : Collection<ColorEntry>
	{
		#region Private fields
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal ColorEntryCollection(Node parent)
        {
            m_Node = new ColorEntryCollectionNode(this, parent);
        }

	    #endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.Colors; }
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the Color object in the collection.
		/// </summary>
		/// <param name="color"></param>
		/// <returns></returns>
		public new int Add(ColorEntry color)
		{
		    color.Node.Parent = Node;
            //return List.Add(color);
            this.InnerList.Add(color);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Color object from the collection.
		/// </summary>
		/// <param name="color"></param>
        public void Remove(ColorEntry color)
		{
            InnerList.Remove(color);
		}

        

        internal ColorEntry GetColorEntry(int IX)
        {
            ColorEntry ret = null;
            foreach (ColorEntry color in InnerList)
            {
                if (color.IX == IX)
                {
                    ret = color;
                    break;
                }
            }
            return ret;
        } 

        internal int GetIXByHtmlValue(string htmlColor)
        {
            int ret = 0;
            htmlColor = htmlColor.ToUpper();
            foreach (ColorEntry entry in InnerList)
            {
                if(htmlColor.Equals(MiscUtils.ColorToString(entry.Color)))
                {
                    ret = entry.IX;
                    break;
                }
            }
            return ret;
        }



        #region Internal Class

        internal class ColorEntryCollectionNode : Node
        {
            #region Private fields
            private ColorEntryCollection m_obj;
            #endregion

            #region Public Constructors
            internal ColorEntryCollectionNode(ColorEntryCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ColorEntryCollectionNode(ColorEntryCollection obj)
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
