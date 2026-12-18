using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Collection of StyleSheets.
	/// </summary>
    public class StyleSheetCollection : Collection<StyleSheet>
	{

		#region Public Constructors 
        private Node m_Node;
        internal StyleSheetCollection(Node parent)
		{
            m_Node = new StyleSheetCollectionNode(this, parent);
		}
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.StyleSheets; }
        }
		#endregion

		#region Public methods
		/// <summary>
		/// Add StyleSheet in the collection.
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		public new int Add(StyleSheet item)
		{
            item.Node.Parent = Node;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove StyleSheet from the collection.
		/// </summary>
		/// <param name="item"></param>
		public void Remove(StyleSheet item)
		{
            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public StyleSheet GetStyleSheet(int ID)
        {
            StyleSheet ret = null;
            if(ID != ShareConst.IntDefault_)
            {
                foreach (StyleSheet styleSheet in InnerList)
                {
                    if (styleSheet.ID == ID)
                    {
                        ret = styleSheet;
                        break;
                    }
                }
            }
            return ret;
        }


        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal StyleSheet GetStyleSheet(String name)
        {
            if (name == null || name.Length == 0)
                return null;
            StyleSheet ret = null;
            foreach (StyleSheet styleSheet in InnerList)
            {
                if ((styleSheet.Name != null && styleSheet.Name == name)
                    || (styleSheet.NameU != null && styleSheet.NameU == name))
                {
                    ret = styleSheet;
                    break;
                }
            }

            return ret;
        }
        /// <summary>
        /// Determines whether an element is in the collections.
        /// </summary>
        /// <param name="styleSheet"></param>
        /// <returns></returns>
        internal new bool Contains(StyleSheet styleSheet)
        {
            return InnerList.Contains(styleSheet);
        }
        internal bool ContainsID(int  id)
        {
            bool ret = false;

            foreach (StyleSheet styleSheet in InnerList)
            {
                if (styleSheet.ID == id)
                {
                    ret = true;
                    break;
                }
            }
            
            return ret;
        }
        internal bool ContainsName(string name)
        {
            bool ret = false;
            if((name != null) && (name != String.Empty))
            {
                foreach (StyleSheet styleSheet in InnerList)
                {
                    if(styleSheet.Name == name)
                    {
                        ret = true;
                        break;
                    }
                }
            }
            return ret;
        }

        internal bool ContainsNameU(string nameU)
        {
            bool ret = false;
            if ((nameU != null) && (nameU != String.Empty))
            {
                foreach (StyleSheet styleSheet in InnerList)
                {
                    if(styleSheet.NameU == nameU)
                    {
                        ret = true;
                        break;
                    }
                }
            }
            return ret;
        }

        internal int GetEqualStyleID(StyleSheet style)
        {
            int ret = -1;
            if (style != null) 
            {
                foreach (StyleSheet styleSheet in InnerList)
                {
                    if ((styleSheet.ID == style.ID)
                        && (styleSheet.Name == style.Name)
                        && (styleSheet.NameU == style.NameU))
                    {
                        ret = styleSheet.ID;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Set references on parent StyleSheet using parent StyleSheet ID.
        /// </summary>
        internal void SetFontName()
        {
            Diagram diagram = GetDiagram();
            if (diagram != null)
            {
                foreach (StyleSheet styleSheet in InnerList)
                {
                    foreach (Char ch in styleSheet.Chars)
                    {
                        Font font = diagram.Fonts.GetFont(ch.Font.Value);
                        if (font != null)
                        {
                            ch.FontName.Value = diagram.Fonts.GetFont(ch.Font.Value).Name;
                        }
                    }
                }
            }
        }

        internal Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent;
            return (Diagram)diagramNode.Obj;
        }


        /// <summary>
        /// Set references on parent StyleSheet using parent StyleSheet ID.
        /// </summary>
        internal void SetStyleSheetFromID()
        {
            foreach (StyleSheet styleSheet in InnerList)
            {
                styleSheet.FillStyle = GetStyleSheet(styleSheet.FillStyle_);
                styleSheet.LineStyle = GetStyleSheet(styleSheet.LineStyle_);
                styleSheet.TextStyle = GetStyleSheet(styleSheet.TextStyle_);
            }
        }
		#endregion

        #region Internal Class

        internal class StyleSheetCollectionNode : Node
        {
            #region Private fields
            private StyleSheetCollection m_obj;
            #endregion

            #region Public Constructors
            internal StyleSheetCollectionNode(StyleSheetCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal StyleSheetCollectionNode(StyleSheetCollection obj)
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
