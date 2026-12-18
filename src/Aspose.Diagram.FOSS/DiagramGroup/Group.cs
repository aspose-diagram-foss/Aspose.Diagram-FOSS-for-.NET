namespace Aspose.Diagram
{   
   
	/// <summary>
    /// Contains elements that control how you add shapes to a group, move members of a group, and select groups.
	/// </summary>
    public class Group
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private SelectMode m_SelectMode = new SelectMode(SelectModeValue.Undefined);
        private DisplayMode m_DisplayMode = new DisplayMode(DisplayModeValue.Undefined);
        private BoolValue m_IsDropTarget = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_IsSnapTarget = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_IsTextEditTarget = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_DontMoveChildren = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Group(Node parent)
        {
            m_Node = new GroupNode(this, parent);
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GroupConst.Group; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_SelectMode.IsDefault &&
                       m_DisplayMode.IsDefault &&
                       m_IsDropTarget.IsDefault &&
                       m_IsSnapTarget.IsDefault &&
                       m_IsTextEditTarget.IsDefault &&
                       m_DontMoveChildren.IsDefault;

            }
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
	    /// Specifies how the user selects a group shape and its members.
	    /// </summary>
	    public SelectMode SelectMode
	    {
	        get { return m_SelectMode; }
            set { m_SelectMode = value; }
        }

	    /// <summary>
	    /// When it is contained in a Group element, the DisplayMode element specifies how a group shape and its members are displayed.
	    /// </summary>
	    public DisplayMode DisplayMode
	    {
	        get { return m_DisplayMode; }
            set { m_DisplayMode = value; }
        }

	    /// <summary>
	    /// Specifies whether the group allows a shape to be added to it when the shape is dropped on the group.
	    /// </summary>
	    public BoolValue IsDropTarget
	    {
	        get { return m_IsDropTarget; }
            set { m_IsDropTarget = value; }
        }

	    /// <summary>
	    /// Specifies whether snapping to a group or to shapes within the group is enabled.
	    /// </summary>
	    public BoolValue IsSnapTarget
	    {
	        get { return m_IsSnapTarget; }
            set { m_IsSnapTarget = value; }
        }

	    /// <summary>
	    /// Specifies how to assign text to a group.
	    /// </summary>
	    public BoolValue IsTextEditTarget
	    {
	        get { return m_IsTextEditTarget; }
            set { m_IsTextEditTarget = value; }
        }

	    /// <summary>
	    /// Specifies whether you can drag shapes in a group by using the mouse.
	    /// </summary>
	    public BoolValue DontMoveChildren
	    {
	        get { return m_DontMoveChildren; }
            set { m_DontMoveChildren = value; }
        }

        #endregion
        

        #region Internal Class

        internal class GroupNode : Node
        {
            #region Private fields
            private Group m_obj;
            #endregion

            #region Public Constructors
            internal GroupNode(Group obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GroupNode(Group obj)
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
