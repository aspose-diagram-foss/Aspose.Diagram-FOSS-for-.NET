using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Defines custom command names that appear on an object's shortcut menu and specifies the actions that the commands take.
	/// </summary>
	public class Act
    {
        #region Private fields

        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
		private Str2Value m_Menu = new Str2Value(ShareConst.Empty);
		private DoubleValue m_Action = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private BoolValue m_Checked = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Disabled = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_ReadOnly = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Invisible = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_BeginGroup = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_FlyoutChild = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_TagName = new Str2Value(ShareConst.Empty);
		private Str2Value m_ButtonFace = new Str2Value(ShareConst.Empty);
		private Str2Value m_SortKey = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Act() : this(null)
        {

        }
        internal Act(Node parent)
        {
            m_Node = new ActNode(this, parent);
            this.ID = 1;
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ActConst.Act; }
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
                       m_ID == ShareConst.IntDefault &&
                       m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_Menu.IsDefault &&
                       m_Action.IsDefault &&
                       m_Checked.IsDefault &&
                       m_Disabled.IsDefault &&
                       m_ReadOnly.IsDefault &&
                       m_Invisible.IsDefault &&
                       m_BeginGroup.IsDefault &&
                       m_FlyoutChild.IsDefault &&
                       m_TagName.IsDefault &&
                       m_ButtonFace.IsDefault &&
                       m_SortKey.IsDefault;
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
        ///  The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }


        /// <summary>
        ///  The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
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
	    ///Specifies the name of the command that appears on the shortcut menu for a shape or page.
	    /// </summary>
	    public Str2Value Menu
	    {
	        get { return m_Menu; }
	    }

	    /// <summary>
	    ///Contains the formula to execute when a user clicks the command name defined in the corresponding Menu element.
	    /// </summary>
	    public DoubleValue Action
	    {
	        get { return m_Action; }
	    }

	    /// <summary>
	    ///Determines whether a check mark is displayed beside the command name on a shape's shortcut menu.
	    /// </summary>
	    public BoolValue Checked
	    {
	        get { return m_Checked; }
	    }

	    /// <summary>
	    ///Disabled element determines whether the command name is displayed on the shortcut menu.
	    /// </summary>
	    public BoolValue Disabled
	    {
	        get { return m_Disabled; }
	    }

	    /// <summary>
	    ///Determines whether the action on a smart tag or shortcut menu is read-only.
	    /// </summary>
	    public BoolValue ReadOnly
	    {
	        get { return m_ReadOnly; }
	    }

	    /// <summary>
	    ///Invisible element indicates whether the action is visible on the smart tag or shortcut menu.
	    /// </summary>
	    public BoolValue Invisible
	    {
	        get { return m_Invisible; }
	    }

	    /// <summary>
	    ///Indicates whether a separator is inserted into the menu above this action.
	    /// </summary>
	    public BoolValue BeginGroup
	    {
	        get { return m_BeginGroup; }
	    }

	    /// <summary>
	    /// Determines whether the action row is a child flyout menu of the last row above it that is not a flyout child.
	    /// </summary>
	    public BoolValue FlyoutChild
	    {
	        get { return m_FlyoutChild; }
	    }

	    /// <summary>
	    ///It contains the name of the smart tag that the action is associated with.
	    /// </summary>
	    public Str2Value TagName
	    {
	        get { return m_TagName; }
	    }

	    /// <summary>
	    ///It identifies the icon that appears next to an item on a shortcut menu.
	    /// </summary>
	    public Str2Value ButtonFace
	    {
	        get { return m_ButtonFace; }
	    }

	    /// <summary>
	    ///It specifies a number that determines the order of actions that appear on a shortcut or smart tag menu.
	    /// </summary>
	    public Str2Value SortKey
	    {
	        get { return m_SortKey; }
	    }

        #endregion
        

        #region Internal Class

        internal class ActNode : Node
        {
            #region Private fields
            private Act m_obj;
            #endregion

            #region Public Constructors
            internal ActNode(Act obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ActNode(Act obj)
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

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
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
            //object copy = this.MemberwiseClone();
            //CloneHelper.CreateDeepCopy(copy);
            //return copy;
            Act copy = new Act(Node);
            copy.IX = this.IX;
            copy.Del = this.Del;
            copy.Name = this.Name;
            copy.NameU = this.NameU;
            copy.ID = this.ID;
            copy.m_Menu = (Str2Value)this.m_Menu.Clone();
            copy.m_Action = (DoubleValue)this.m_Action.Clone();
            copy.m_Checked = (BoolValue)this.m_Checked.Clone();
            copy.m_Disabled = (BoolValue)this.m_Disabled.Clone();
            copy.m_ReadOnly = (BoolValue)this.m_ReadOnly.Clone();
            copy.m_Invisible = (BoolValue)this.m_Invisible.Clone();
            copy.m_BeginGroup = (BoolValue)this.m_BeginGroup.Clone();
            copy.m_FlyoutChild = (BoolValue)this.m_FlyoutChild.Clone();
            copy.m_TagName = (Str2Value)this.m_TagName.Clone();
            copy.m_ButtonFace = (Str2Value)this.m_ButtonFace.Clone();
            copy.m_SortKey = (Str2Value)this.m_SortKey.Clone();
            return copy;
        }

        #endregion
	}
}
