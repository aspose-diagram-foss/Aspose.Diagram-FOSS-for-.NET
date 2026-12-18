namespace Aspose.Diagram
{

	/// <summary>
	/// Contains the text of a shape. 
	/// </summary>
	public class Text
	{
		#region Private fields
        private FormatTxtCollection m_Value = new FormatTxtCollection();
        private Node m_Node;
		#endregion


        #region Public field
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Text() : this(null)
        {
        }
        internal Text(Node parent)
        {
            m_Node = new TextNode(this, parent);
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

	    internal bool IsDefault
	    {
            get
            {
                return m_Value.IsDefault;
            }
	    }
        /// <summary>
        /// FormatTxt collection which contains the text of a shape. 
        /// </summary>
        public FormatTxtCollection Value
	    {
	        get { return m_Value; }
	    }

	    internal string GetMaxTextValue()
	    {
	        string maxText = "";
	        for (int i = 0; i < Value.Count; i++)
	        {
	            FormatTxt formatTxt = Value[i];

	            if (formatTxt is Txt)
	            {
	                Txt txt = (Txt) formatTxt;
	                if (txt.Text.Length > maxText.Length)
	                {
	                    maxText = txt.Text;
	                }
	            }
	        }
            return maxText;
	    }

        internal Shape GetShape()
        {
            Shape.ShapeNode shapeNode =
               (Shape.ShapeNode)this.Node.Parent;
            return (Shape)shapeNode.Obj;
        }

        #endregion
        #region Internal Class

        internal class TextNode : Node
        {
            #region Private fields
            private Text m_obj;
            #endregion

            #region Public Constructors
            internal TextNode(Text obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TextNode(Text obj)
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

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Text copy = new Text(Node);
            copy.m_Value = new FormatTxtCollection();

            foreach (FormatTxt txt in this.m_Value)
            {
                if(txt is Txt)
                {
                    Txt t = (Txt)txt;
                    Txt newTxt = new Txt(t.Value);                    
                    newTxt.Text = t.Text;
                    copy.m_Value.Add(newTxt);
                }
                else if (txt is Tp)
                {
                    Tp t = (Tp)txt;
                    Tp newTxt = new Tp(t.IX);
                    copy.m_Value.Add(newTxt);
                }
                else if (txt is Cp)
                {
                    Cp t = (Cp)txt;
                    Cp newTxt = new Cp(t.IX);
                    copy.m_Value.Add(newTxt);
                }
                else if (txt is Pp)
                {
                    Pp t = (Pp)txt;
                    Pp newTxt = new Pp(t.IX);
                    copy.m_Value.Add(newTxt);
                }
                else if (txt is Fld)
                {
                    Fld t = (Fld)txt;
                    Fld newTxt = new Fld(t.IX,GetShape());
                    copy.m_Value.Add(newTxt);
                }
            }
            return copy;



        }

        #endregion
	}

    

}
