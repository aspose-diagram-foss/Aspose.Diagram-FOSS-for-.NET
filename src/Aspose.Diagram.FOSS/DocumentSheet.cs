using System;


namespace Aspose.Diagram
{
	/// <summary>
	/// Specifies a document's ShapeSheet structure.
	/// </summary>
    public class DocumentSheet
	{
		#region Private fields
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private Guid m_UniqueID = Guid.Empty;
        private StyleSheet m_LineStyle;
        private StyleSheet m_FillStyle;
        private StyleSheet m_TextStyle;
        private Node m_Node;

        private DocProps m_DocProps;
        private ScratchCollection m_Scratchs;
        private ConnectionCollection m_Connections;
        private ConnectionABCDCollection m_ConnectionABCDs;
        private UserCollection m_Users;
        private PropCollection m_Props;
        private HyperlinkCollection m_Hyperlinks;
        private ReviewerCollection m_Reviewers;
        private AnnotationCollection m_Annotations;
	    private Foreign m_Foreign;
        private ForeignData m_ForeignData;
		#endregion

		#region Public Constructors 
        internal DocumentSheet(Node parent)
		{
            m_Node = new DocumentSheetNode(this, parent);
            Init();
		}

		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DocumentSheetConst.DocumentSheet; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_UniqueID == Guid.Empty &&
                       m_LineStyle == null &&
                       m_FillStyle == null &&
                       m_TextStyle == null &&
                       m_DocProps.IsDefault &&
                       m_Scratchs.IsDefault &&
                       m_Connections.IsDefault &&
                       m_ConnectionABCDs.IsDefault &&
                       m_Users.IsDefault &&
                       m_Props.IsDefault &&
                       m_Hyperlinks.IsDefault &&
                       m_Reviewers.IsDefault &&
                       m_Annotations.IsDefault &&
                       m_Foreign.IsDefault &&
                       m_ForeignData.IsDefault;
            }
        }


        /// <summary>
        /// The name of the element. 
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        /// <summary>
        /// The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }

        /// <summary>
        /// StyleSheet element from which this style inherits line formatting.
        /// </summary>
        public StyleSheet LineStyle
        {
            get { return m_LineStyle; }
            set { m_LineStyle = value; }
        }

        /// <summary>
        /// StyleSheet element from which this style inherits fill formatting.
        /// </summary>
        public StyleSheet FillStyle
        {
            get { return m_FillStyle; }
            set { m_FillStyle = value; }
        }

        /// <summary>
        ///  StyleSheet element from which this style inherits text formatting.
        /// </summary>
        public StyleSheet TextStyle
        {
            get { return m_TextStyle; }
            set { m_TextStyle = value; }
        }

        /// <summary>
        /// A GUID (globally unique identifier) identifying the shape.
        /// </summary>
	    public Guid UniqueID
	    {
	        get { return m_UniqueID; }
	        set { m_UniqueID = value; }
	    }

        #region Public properties

        /// <summary>
        /// Contains elements that control the document's preview quality, scope, and output format.
        /// </summary>
        public DocProps DocProps
        {
            get { return m_DocProps; }
        }
        
        /// <summary>
        /// Contains a collection of Scratch elements.
        /// </summary>
        public ScratchCollection Scratchs
        {
            get { return m_Scratchs; }
        }
        /// <summary>
        /// Contains a collection of Connection elements.
        /// </summary>
        public ConnectionCollection Connections
        {
            get { return m_Connections; }
        }
        /// <summary>
        /// Contains a collection of ConnectionABCD elements.
        /// </summary>
        public ConnectionABCDCollection ConnectionABCDs
        {
            get { return m_ConnectionABCDs; }
        }
        /// <summary>
        /// Contains a collection of User elements.
        /// </summary>
        public UserCollection Users
        {
            get { return m_Users; }
        }
        /// <summary>
        /// Contains a collection of Prop elements.
        /// </summary>
        public PropCollection Props
        {
            get { return m_Props; }
        }
        /// <summary>
        /// Contains a collection of Hyperlink elements.
        /// </summary>
        public HyperlinkCollection Hyperlinks
        {
            get { return m_Hyperlinks; }
        }
        /// <summary>
        /// Contains elements that contain identifying information about a document reviewer.
        /// </summary>
        public ReviewerCollection Reviewers
        {
            get { return m_Reviewers; }
        }
        /// <summary>
        /// Contains elements that contain information about comments inserted into a document page.
        /// </summary>
        public AnnotationCollection Annotations
        {
            get { return m_Annotations; }
        }     
        /// <summary>
        /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
        /// </summary>
        public ForeignData ForeignData
        {
            get { return m_ForeignData; }
        }

        /// <summary>
        /// Contains elements specifying the width and height of an object from another program used in a Microsoft Visio document. Also includes elements specifying the distance the object's image is offset within its borders.
        /// </summary>
        public Foreign Foreign
        {
            get { return m_Foreign; }
        }

        #endregion

        #endregion

        internal Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent;
            return (Diagram)diagramNode.Obj;
        }

        #region Private methods
        private void Init()
        {
            m_DocProps = new DocProps(Node);           
            m_Scratchs = new ScratchCollection(Node);
            m_Connections = new ConnectionCollection(Node);
            m_ConnectionABCDs = new ConnectionABCDCollection(Node);          
            m_Users = new UserCollection(Node);
            m_Props = new PropCollection(Node);
            m_Hyperlinks = new HyperlinkCollection(Node);
            m_Reviewers = new ReviewerCollection(Node);
            m_Annotations = new AnnotationCollection(Node);
            m_Foreign = new Foreign(Node);
            m_ForeignData = new ForeignData(Node);

        }
        #endregion

        #region Internal Class

        internal class DocumentSheetNode : Node
        {
            #region Private fields
            private DocumentSheet m_obj;
            #endregion

            #region Public Constructors
            internal DocumentSheetNode(DocumentSheet obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DocumentSheetNode(DocumentSheet obj)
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
