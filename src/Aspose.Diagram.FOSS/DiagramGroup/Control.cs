using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
   
	/// <summary>
	/// Contains elements for the x- and y-coordinates of each control handle defined for a shape, and elements that specify the way the control handle should behave.
	/// </summary>
	public class Control : ICloneable
    {
        #region Private fields
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_XDyn = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_YDyn = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private ConType m_XCon = new ConType(ConValue.Undefined);
		private ConType m_YCon = new ConType(ConValue.Undefined);
		private BoolValue m_CanGlue = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_Prompt = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Control() : this(null)
        {

        }
        internal Control(Node parent)
        {
            m_Node = new ControlNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ControlConst.Control; }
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
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_XDyn.IsDefault &&
                       m_YDyn.IsDefault &&
                       m_XCon.IsDefault &&
                       m_YCon.IsDefault &&
                       m_CanGlue.IsDefault &&
                       m_Prompt.IsDefault;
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
	    ///The x-coordinate that indicates the location of a shape's control handle.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///The y-coordinate that indicates the location of a shape's control handle.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
	    ///Specifies the x-coordinate for a control handle's anchor point in local coordinates. The anchor point is used for rubber-banding during dynamics.
	    /// </summary>
	    public DoubleValue XDyn
	    {
	        get { return m_XDyn; }
            set { m_XDyn = value; }
	    }

	    /// <summary>
	    ///Specifies the y-coordinate for a control handle's anchor point in local coordinates. The anchor point is used for rubber-banding during dynamics.
	    /// </summary>
	    public DoubleValue YDyn
	    {
	        get { return m_YDyn; }
            set { m_YDyn = value; }
	    }

	    /// <summary>
	    ///Specifies the type of behavior the x-coordinate of the control handle exhibits after the handle is moved.
	    /// </summary>
	    public ConType XCon
	    {
	        get { return m_XCon; }
            set { m_XCon = value; }
	    }

	    /// <summary>
	    ///Specifies the type of behavior the x-coordinate of the control handle exhibits after the handle is moved.
	    /// </summary>
	    public ConType YCon
	    {
	        get { return m_YCon; }
            set { m_YCon = value; }
	    }

	    /// <summary>
	    ///Determines whether a control handle can be glued to other shapes.
	    /// </summary>
	    public BoolValue CanGlue
	    {
	        get { return m_CanGlue; }
            set { m_CanGlue = value; }
	    }

	    /// <summary>
	    ///Prompt element specifies descriptive text that appears as a tool tip when the mouse pointer is paused over a shape's control handle.
	    /// </summary>
	    public Str2Value Prompt
	    {
	        get { return m_Prompt; }
            set { m_Prompt = value; }
	    }

        #endregion

       

        #region Internal Class

        internal class ControlNode : Node
        {
            #region Private fields
            private Control m_obj;
            #endregion

            #region Public Constructors
            internal ControlNode(Control obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ControlNode(Control obj)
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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
