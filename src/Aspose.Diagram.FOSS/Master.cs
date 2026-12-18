using System;
using Aspose.Diagram.Manipulation;
using System.Collections;
namespace Aspose.Diagram
{
   
	/// <summary>
    /// Contains elements that define a master for the document. A master is a shape on a stencil that you use repeatedly to create drawings. When you drag a shape from a stencil onto the drawing page, the shape becomes an instance of that master, and a local copy of the master is included in the document.
	/// </summary>
    public class Master : IDisposable
	{

		#region Private fields


        private int m_Id = ShareConst.IntDefault;
        private Guid m_BaseId = Guid.Empty;
        private Guid m_UniqueId = Guid.Empty;
        private BOOL m_MatchByName = ShareConst.BoolDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
	    private IconSizeValue m_IconSize = IconSizeValue.Undefined;
        private int m_PatternFlags = ShareConst.IntDefault;
        private int m_MasterType = ShareConst.IntDefault;
        private string m_Prompt = null;
        private BOOL m_Hidden = ShareConst.BoolDefault;
        private BOOL m_IconUpdate = ShareConst.BoolDefault;
	    private AlignNameValue m_AlignName = AlignNameValue.Undefined;
        private ArrayList m_relList = new ArrayList();
	    private PageSheet m_PageSheet;
        private ShapeCollection m_Shapes;
        private byte[] m_Icon = null;
	    private ConnectCollection m_Connects;
        private Node m_Node;

        private string m_relId = null;

		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
		public Master() : this(null)
		{
            
		}

        internal Master(Node parent)
        {

            m_Node = new MasterNode(this, parent);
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
            get { return MasterConst.Master; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.IntDefault &&
                       m_BaseId == Guid.Empty &&
                       m_UniqueId == Guid.Empty &&
                       m_MatchByName == ShareConst.BoolDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_IconSize == IconSizeValue.Undefined &&
                       m_PatternFlags == ShareConst.IntDefault &&
                       m_Prompt == null &&
                       m_Hidden == ShareConst.BoolDefault &&
                       m_IconUpdate == ShareConst.BoolDefault &&
                       m_AlignName == AlignNameValue.Undefined &&
                       m_PageSheet.IsDefault &&
                       m_Shapes.IsDefault &&
                       m_Icon == null &&
                       m_Connects.IsDefault;
            }
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            m_PageSheet = null;
            if (m_Shapes != null)
            {
                m_Shapes.Dispose();
            }
            m_Shapes = null;
            m_Connects = null;

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The unique ID of the element within its parent element.
        /// </summary>
	    public int ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// A GUID (globally unique identifier) that identifies the master across documents.
        /// </summary>
        public Guid BaseID
	    {
	        get { return m_BaseId; }
	        set { m_BaseId = value; }
	    }
        /// <summary>
        /// A GUID that identifies the master within the document.
        /// </summary>
        public Guid UniqueID
	    {
	        get { return m_UniqueId; }
	        set { m_UniqueId = value; }
	    }
        /// <summary>
        /// The MatchByName attribute determines how Microsoft Visio decides if a document master is already present when an instance of a master is dropped on the drawing page. It allows changes made to a document master to apply to new instances of the master, even if the instances are dragged from a stand-alone stencil file.
        /// </summary>
        public BOOL MatchByName
	    {
	        get { return m_MatchByName; }
	        set { m_MatchByName = value; }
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
        /// The size of the element's icon.
        /// </summary>
	    public IconSizeValue IconSize
	    {
	        get { return m_IconSize; }
	        set { m_IconSize = value; }
	    }
        /// <summary>
        /// The PatternFlags attribute determines whether a master behaves as a custom pattern.
        /// </summary>
	    public int PatternFlags
	    {
	        get { return m_PatternFlags; }
	        set { m_PatternFlags = value; }
	    }
        /// <summary>
        /// The status bar and tool tip prompt for the element.
        /// </summary>
	    public string Prompt
	    {
	        get { return m_Prompt; }
	        set { m_Prompt = value; }
	    }
        /// <summary>
        /// Specifies whether the master is hidden in the user interface.
        /// </summary>
        public BOOL Hidden
	    {
	        get { return m_Hidden; }
	        set { m_Hidden = value; }
	    }
        /// <summary>
        /// Specifies whether the icon is automatically generated from the master itself.
        /// </summary>
        public BOOL IconUpdate
	    {
	        get { return m_IconUpdate; }
	        set { m_IconUpdate = value; }
	    }

       

        /// <summary>
        /// Specifies whether the master's text in the stencil window is aligned left, right, or center.
        /// </summary>
	    public AlignNameValue AlignName
	    {
	        get { return m_AlignName; }
	        set { m_AlignName = value; }
	    }

        /// <summary>
        /// Collection of Shape objects.
        /// </summary>
        public ShapeCollection Shapes
        {
            get
            {
                return m_Shapes;
            }
        }

        /// <summary>
        /// Contains a Connect element for each connection between two shapes in a drawing.
        /// </summary>
	    public ConnectCollection Connects
	    {
	        get { return m_Connects; }
	    }

        /// <summary>
        /// Specifies a MIME (Multipurpose Internet Mail Extensions) encoded binary icon (in .ico format) for a Master or MasterShortcut element in a document.
        /// </summary>
	    public byte[] Icon
	    {
	        get { return m_Icon; }
	        set { m_Icon = value; }
	    }
        /// <summary>
        /// Contains elements that define the page sheet for a Page or Master element.
        /// </summary>
	    public PageSheet PageSheet
	    {
	        get { return m_PageSheet; }
	    }
        /// <summary>
        /// The PatternFlags attribute determines whether a master behaves as a custom pattern.
        /// </summary>
        internal int MasterType
        {
            get { return m_MasterType; }
            set { m_MasterType = value; }
        }

        internal ArrayList RelList
        {
            get { return m_relList; }
            set { m_relList = value; }
        }

        internal string RelId
        {
            get { return m_relId; }
            set { m_relId = value; }
        }
        internal int Index
        {
            get
            {
                for (int i = 0; i < this.GetDiagram().Masters.Count; i++)
                {
                    Master p = this.GetDiagram().Masters[i];
                    if (p == this)
                        return i;
                }
                return -1;
            }
        }
	    #endregion

        #region Private methods

	    private void Init()
	    { 
            m_PageSheet = new PageSheet(Node);
            m_Shapes = m_PageSheet.Shapes;
            m_Connects = new ConnectCollection(Node);
	    }
        private Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent.Parent;
            return (Diagram)diagramNode.Obj;
        }

	    #endregion

        #region Internal Class

        internal class MasterNode : Node
        {
            #region Private fields
            private Master m_obj;
            #endregion

            #region Public Constructors
            internal MasterNode(Master obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal MasterNode(Master obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            internal Master Obj
            {
                get { return m_obj; }
            }
            #endregion

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
            }
            #endregion
        }
        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion

        #endregion

	}
}
