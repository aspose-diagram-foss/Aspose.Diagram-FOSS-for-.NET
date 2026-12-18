namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that contain information about comments inserted into a document page.
	/// </summary>
	public class Annotation
	{
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private int m_ShapeID = ShareConst.IntDefault;
        private Node m_Node;
		private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private IntValue m_ReviewerID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private IntValue m_MarkerIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private DateValue m_Date = new DateValue(ShareConst.DateDefault, MeasureConst.Undefined);
        private DateValue m_EditDate = new DateValue(ShareConst.DateDefault, MeasureConst.Undefined);
		private Str2Value m_Comment = new Str2Value(ShareConst.Empty);
		private IntValue m_LangID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 

        internal Annotation(Node parent)
		{
            m_Node = new AnnotationNode(this, parent);
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.AnnotationConst.Annotation; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_ReviewerID.IsDefault &&
                       m_MarkerIndex.IsDefault &&
                       m_Date.IsDefault &&
                       m_Comment.IsDefault &&
                       m_LangID.IsDefault;

            }
        }
        /// <summary>
        ///  The shape ID of the comment.
        /// </summary>
        public int ShapeID
        {
            get { return m_ShapeID; }
            set { m_ShapeID = value; }
        }
        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///The x-coordinate of the comment marker in page coordinates.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
	    }

	    /// <summary>
	    ///The y-coordinate of the comment marker in page coordinates.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
	    }

	    /// <summary>
	    ///Contains the ID number of the reviewer adding markup to the document.
	    /// </summary>
	    public IntValue ReviewerID
	    {
	        get { return m_ReviewerID; }
	    }

	    /// <summary>
	    ///Specifies the index number assigned to a comment marker.
	    /// </summary>
	    public IntValue MarkerIndex
	    {
	        get { return m_MarkerIndex; }
	    }

	    /// <summary>
        ///specifies when a comment was created
	    /// </summary>
	    public DateValue Date
	    {
	        get { return m_Date; }
	    }

        /// <summary>
        ///Specifies when a comment was last changed
        /// </summary>
        public DateValue EditDate
        {
            get { return m_EditDate; }
        }
	    /// <summary>
	    ///Contains the comment text in string format for a shape.
	    /// </summary>
	    public Str2Value Comment
	    {
	        get { return m_Comment; }
	    }

	    /// <summary>
	    ///Indicates the locale ID (LCID) of the language in which the cell formula, text, custom property, or comment was entered.
	    /// </summary>
	    public IntValue LangID
	    {
	        get { return m_LangID; }
	    }

	    #endregion

        #region Internal Class

        internal class AnnotationNode : Node
        {
            #region Private fields
            private Annotation m_obj;
            #endregion

            #region Public Constructors
            internal AnnotationNode(Annotation obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal AnnotationNode(Annotation obj)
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
