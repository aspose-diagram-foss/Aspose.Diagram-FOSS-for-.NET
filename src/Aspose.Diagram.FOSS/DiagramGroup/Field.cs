using System;


namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that specify functions and formulas inserted in the shape's text.
	/// </summary>
	public class Field
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
	    private Value m_Value;
		private DoubleValue m_EditMode = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
	    private Value m_Format;
		private TypeField m_Type = new TypeField(TypeFieldValue.Undefined);
        private DoubleValue m_UICat = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_UICod = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_UIFmt = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private Calendar m_Calendar = new Calendar(CalendarValue.Undefined);
		private ObjectKind m_ObjectKind = new ObjectKind(ObjectKindValue.Undefined);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Field() : this(null)
        {
            
        }
        internal Field(Node parent)
        {
            m_Node = new FieldNode(this, parent);
            m_Value = new Value(DGConst.Value, m_Node);
            m_Format = new Value(DGConst.FieldConst.Format, m_Node);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.FieldConst.Field; }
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
                       m_Value.IsDefault &&
                       m_EditMode.IsDefault &&
                       m_Format.IsDefault &&
                       m_Type.IsDefault &&
                       m_UICat.IsDefault &&
                       m_UICod.IsDefault &&
                       m_UIFmt.IsDefault &&
                       m_Calendar.IsDefault &&
                       m_ObjectKind.IsDefault;
            }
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
	    ///It contains the value for a text field.
	    /// </summary>
	    public Value Value
	    {
	        get { return m_Value; }
	    }

        
	    /// <summary>
	    ///Reserved for future use.
	    /// </summary>
	    public DoubleValue EditMode
	    {
	        get { return m_EditMode; }
	    }

	    /// <summary>
	    ///Format element specifies the formatting for a text field that is a string, number, date or time, duration, or currency. The text field type is specified in the corresponding Type element.
	    /// </summary>
	    public Value Format
	    {
	        get { return m_Format; }
	    }

	    /// <summary>
	    ///Type specifies a data type for the text field value.
	    /// </summary>
	    public TypeField Type
	    {
	        get { return m_Type; }
	    }

	    /// <summary>
	    ///Specifies the category of an inserted field in versions of Microsoft Visio earlier than Visio 2000.
	    /// </summary>
        public DoubleValue UICat
	    {
	        get { return m_UICat; }
	    }

	    /// <summary>
	    ///Specifies the code of an inserted field in versions of Microsoft Visio earlier than Visio 2000.
	    /// </summary>
	    public DoubleValue UICod
	    {
            get { return m_UICod; }
	    }

	    /// <summary>
	    ///Specifies the format of an inserted field in versions of Microsoft Visio earlier than Visio 2000.
	    /// </summary>
	    public DoubleValue UIFmt
	    {
            get { return m_UIFmt; }
	    }

	    /// <summary>
	    ///Determines the calendar that is used for custom properties, text fields, and element formulas.
	    /// </summary>
	    public Calendar Calendar
	    {
	        get { return m_Calendar; }
	    }

	    /// <summary>
	    ///Indicates the type of text field.
	    /// </summary>
	    public ObjectKind ObjectKind
	    {
	        get { return m_ObjectKind; }
	    }

        #endregion

        #region Internal Class

        internal class FieldNode : Node
        {
            #region Private fields
            private Field m_obj;
            #endregion

            #region Public Constructors
            internal FieldNode(Field obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FieldNode(Field obj)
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
            Field copy = new Field(Node);
            copy.m_Value = (Value)this.m_Value.Clone();
            copy.m_Format = (Value)this.m_Format.Clone();
		    copy.m_EditMode = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_EditMode =(DoubleValue)this.m_EditMode.Clone();
		    copy.m_Type = new TypeField(TypeFieldValue.Undefined);
            copy.m_Type = (TypeField)this.m_Type.Clone();
            copy.m_UICat = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_UICat = (DoubleValue)this.m_UICat.Clone();
            copy.m_UICod = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_UICod = (DoubleValue)this.m_UICod.Clone();
           copy.m_UIFmt = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
           copy.m_UIFmt = (DoubleValue)this.m_UIFmt.Clone();
		    copy.m_Calendar = new Calendar(CalendarValue.Undefined);
            copy.m_Calendar = (Calendar)this.m_Calendar.Clone();
		    copy.m_ObjectKind = new ObjectKind(ObjectKindValue.Undefined);
            copy.m_ObjectKind = (ObjectKind)this.m_ObjectKind.Clone();
            copy.IX = this.IX;
            copy.Del = this.Del;

            return copy;

        }

        #endregion
	}
}
