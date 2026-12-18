using System;


namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that define the page sheet for a Page or Master element.
	/// </summary>
    public class PageSheet
	{
		#region Private fields
        private Guid m_UniqueID = Guid.Empty;
        private StyleSheet m_LineStyle;
        private StyleSheet m_FillStyle;
        private StyleSheet m_TextStyle;
        private Node m_Node;

        private XForm m_XForm;
        private PageProps m_PageProps;
        private RulerGrid m_RulerGrid;
        private PageLayout m_PageLayout;
        private PrintProps m_PrintProps;
        private ScratchCollection m_Scratchs;
        private ConnectionCollection m_Connections;
        private ConnectionABCDCollection m_ConnectionABCDs;
        private ActCollection m_Acts;
        private LayerCollection m_Layers;
        private UserCollection m_Users;
        private PropCollection m_Props;
        private HyperlinkCollection m_Hyperlinks;
        private SmartTagDefCollection m_SmartTagDefs;
        private AnnotationCollection m_Annotations;
	    private Foreign m_Foreign;
        private ForeignData m_ForeignData;
        private ShapeCollection m_Shapes;

        private ThemeProps m_ThemeProps;
        
		#endregion

		#region Public Constructors 
        internal PageSheet(Node parent)
		{
            m_Node = new PageSheetNode(this, parent);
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
            get { return PageSheetConst.PageSheet; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_UniqueID == Guid.Empty &&
                       m_LineStyle == null &&
                       m_FillStyle == null &&
                       m_TextStyle == null &&
                       m_XForm.IsDefault &&
                       m_PageProps.IsDefault &&
                       m_RulerGrid.IsDefault &&
                       m_PageLayout.IsDefault &&
                       m_PrintProps.IsDefault &&
                       m_Scratchs.IsDefault &&
                       m_Connections.IsDefault &&
                       m_ConnectionABCDs.IsDefault &&
                       m_Acts.IsDefault &&
                       m_Layers.IsDefault &&
                       m_Users.IsDefault &&
                       m_Props.IsDefault &&
                       m_Hyperlinks.IsDefault &&
                       m_SmartTagDefs.IsDefault &&
                       m_Foreign.IsDefault &&
                       m_ForeignData.IsDefault;
            }
        }


        /// <summary>
        /// StyleSheet element from which the PageSheet inherits line formatting.
        /// </summary>
        public StyleSheet LineStyle
        {
            get { return m_LineStyle; }
            set { m_LineStyle = value; }
        }

        /// <summary>
        /// StyleSheet element from which the PageSheet inherits fill formatting.
        /// </summary>
        public StyleSheet FillStyle
        {
            get { return m_FillStyle; }
            set { m_FillStyle = value; }
        }

        /// <summary>
        /// Copies pagesheet from a source object.
        /// </summary>
        ///<param name="source">source pagesheet.</param>
        public void Copy(PageSheet source)
        {

            this.m_ThemeProps = (ThemeProps)source.ThemeProps.Clone();
            this.m_PageProps =(PageProps) source.m_PageProps.Clone();
        }
        /// <summary>
        /// StyleSheet element from which the PageSheet inherits text formatting.
        /// </summary>
        public StyleSheet TextStyle
        {
            get { return m_TextStyle; }
            set { m_TextStyle = value; }
        }

        /// <summary>
        /// A GUID (globally unique identifier) for the element.
        /// </summary>
	    public Guid UniqueID
	    {
	        get { return m_UniqueID; }
	        set { m_UniqueID = value; }
	    }

        /// <summary>
        /// Contains elements specifying general positioning information about a shape.
        /// </summary>
        public XForm XForm
        {
            get { return m_XForm; }
        }

        /// <summary>
        /// Contains Diagram that control page attributes, such as the page width, height, and scale.
        /// </summary>
        public PageProps PageProps
        {
            get { return m_PageProps; }
        }
        /// <summary>
        /// Contains elements that specify the settings of the page's rulers and grid.
        /// </summary>
        public RulerGrid RulerGrid
        {
            get { return m_RulerGrid; }
        }
        /// <summary>
        /// Contains Diagram that control the page layout settings for shapes and connectors, such as spacing between all shapes on the page, spacing between all connectors on the page, and routing style for all connectors on the page.
        /// </summary>
        public PageLayout PageLayout
        {
            get { return m_PageLayout; }
        }
        /// <summary>
        /// Contains elements that control how the drawing page is formatted (appears) on the printer page.
        /// </summary>
        public PrintProps PrintProps
        {
            get { return m_PrintProps; }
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
        /// Contains a collection of Act elements.
        /// </summary>
        public ActCollection Acts
        {
            get { return m_Acts; }
        }
        /// <summary>
        /// Contains a collection of Layer elements.
        /// </summary>
        public LayerCollection Layers
        {
            get { return m_Layers; }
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
        /// Contains a collection of SmartTagDef elements.
        /// </summary>
        public SmartTagDefCollection SmartTagDefs
        {
            get { return m_SmartTagDefs; }
        }

        /// <summary>
        /// Contains elements that contain information about comments inserted into a document page.
        /// </summary>
        public AnnotationCollection Annotations
        {
            get { return m_Annotations; }
        }   
 
        /// <summary>
        /// Contains elements specifying the width and height of an object from another program used in a Microsoft Visio document. Also includes elements specifying the distance the object's image is offset within its borders.
        /// </summary>
        public Foreign Foreign
        {
            get { return m_Foreign; }
        }
        
        /// <summary>
        /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
        /// </summary>
        public ForeignData ForeignData
        {
            get { return m_ForeignData; }
        }

        /// <summary>
        /// Collection of Shape objects. It's the same collection as in Page/Master.
        /// </summary>
        internal ShapeCollection Shapes
        {
            get
            {
                return m_Shapes;
            }
        }

        internal ThemeProps ThemeProps
        {
            get { return m_ThemeProps; }
        }
        internal void SetInternalPrintProps(PrintProps props)
        {
            this.m_PrintProps = props;
        }
	    #endregion

        #region Private methods
        private void Init()
        {
            m_XForm = new XForm(Node);
            m_PageProps = new PageProps(Node);
            m_RulerGrid = new RulerGrid(Node);
            m_PageLayout = new PageLayout(Node);
            m_PrintProps = new PrintProps(Node);
            m_Scratchs = new ScratchCollection(Node);
            m_Connections = new ConnectionCollection(Node);
            m_ConnectionABCDs = new ConnectionABCDCollection(Node);
            m_Acts = new ActCollection(Node);
            m_Layers = new LayerCollection(Node);
            m_Users = new UserCollection(Node);
            m_Props = new PropCollection(Node);
            m_Hyperlinks = new HyperlinkCollection(Node);
            m_SmartTagDefs = new SmartTagDefCollection(Node);
            m_Annotations = new AnnotationCollection(Node);
            m_Foreign = new Foreign(Node);
            m_ForeignData = new ForeignData(Node);
            m_Shapes = new ShapeCollection(Node);
            m_ThemeProps = new ThemeProps(Node);

        }
        #endregion

        #region Internal Class

        internal class PageSheetNode : Node
        {
            #region Private fields
            private PageSheet m_obj;
            #endregion

            #region Public Constructors
            internal PageSheetNode(PageSheet obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PageSheetNode(PageSheet obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return Obj.IsDefault; }
            }

            internal PageSheet Obj
            {
                get { return m_obj; }
            }

            #endregion

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, Obj.UniqueID);
            }
            #endregion
        }
        #endregion
	}
}
