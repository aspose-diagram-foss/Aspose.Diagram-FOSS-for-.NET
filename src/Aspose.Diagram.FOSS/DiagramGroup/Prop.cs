using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Contains elements for defining custom properties and elements for associating data with a shape.
	/// </summary>
	public class Prop
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private Value m_Value;    
		private Str2Value m_Prompt = new Str2Value(ShareConst.Empty);
		private Str2Value m_Label = new Str2Value(ShareConst.Empty);
		private StrValue m_Format = new StrValue(ShareConst.Empty);
		private Str2Value m_SortKey = new Str2Value(ShareConst.Empty);
		private TypeProp m_Type = new TypeProp(TypePropValue.Undefined);
		private BoolValue m_Invisible = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Verify = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private IntValue m_LangID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private Calendar m_Calendar = new Calendar(CalendarValue.Undefined);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Prop() : this(null)
        {
        }
        internal Prop(Node parent)
        {
            m_Node = new PropNode(this, parent);
            m_Value = new Value(DGConst.Value, m_Node);
            ID = 1;
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.PropConst.Prop; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_ID == ShareConst.IntDefault &&
                       m_Value.IsDefault &&
                       m_Prompt.IsDefault &&
                       m_Label.IsDefault &&
                       m_Format.IsDefault &&
                       m_SortKey.IsDefault &&
                       m_Type.IsDefault &&
                       m_Invisible.IsDefault &&
                       m_Verify.IsDefault &&
                       m_LangID.IsDefault &&
                       m_Calendar.IsDefault;
            }
        }

	    /// <summary>
	    ///Contains solution-specific, well-formed XML data that is prefixed in an explicit namespace and is stored with a document.
	    /// </summary>
	    public Value Value
	    {
	        get { return m_Value; }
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
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///Prompt element specifies descriptive or instructional text that appears to users in the Custom Properties dialog box when the property is selected. This text also appears as a tool tip when the mouse pointer is paused over the property in the Custom Properties window.
	    /// </summary>
	    public Str2Value Prompt
	    {
	        get { return m_Prompt; }
	    }

	    /// <summary>
	    ///Specifies the label that appears to users in the Custom Properties dialog box.
	    /// </summary>
	    public Str2Value Label
	    {
	        get { return m_Label; }
	    }

	    /// <summary>
	    ///Format element specifies the formatting of a custom property that is a string, fixed list, number, variable list, date or time, duration, or currency. The custom property type is specified in the corresponding Type element.
	    /// </summary>
	    public StrValue Format
	    {
	        get { return m_Format; }
	    }

	    /// <summary>
	    ///It specifies a key that determines the order in which custom properties are listed in the application's user interface.
	    /// </summary>
	    public Str2Value SortKey
	    {
	        get { return m_SortKey; }
	    }

	    /// <summary>
	    ///Type specifies a data type for the custom property value.
	    /// </summary>
	    public TypeProp Type
	    {
	        get { return m_Type; }
	    }

	    /// <summary>
	    ///Invisible element specifies whether the custom property is visible in the Custom Properties dialog box in Microsoft Visio.
	    /// </summary>
	    public BoolValue Invisible
	    {
	        get { return m_Invisible; }
	    }

	    /// <summary>
	    ///Specifies whether the user is queried to enter custom property information for a shape when an instance is created or the shape is duplicated or copied.
	    /// </summary>
	    public BoolValue Verify
	    {
	        get { return m_Verify; }
	    }

	    /// <summary>
	    ///Indicates the locale ID (LCID) of the language in which the cell formula, text, custom property, or comment was entered.
	    /// </summary>
	    public IntValue LangID
	    {
	        get { return m_LangID; }
	    }

	    /// <summary>
	    ///Determines the calendar that is used for custom properties, text fields, and element formulas.
	    /// </summary>
	    public Calendar Calendar
	    {
	        get { return m_Calendar; }
	    }

        #endregion

        

        #region Internal Class

        internal class PropNode : Node
        {
            #region Private fields
            private Prop m_obj;
            #endregion

            #region Public Constructors
            internal PropNode(Prop obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PropNode(Prop obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
            }
            #endregion
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public Prop Clone()
        {
            Prop clone = new Prop();
            clone.ID = ID;
            clone.Del = Del;
            clone.Name = Name;
            clone.NameU = NameU;

            clone.Prompt.Value = Prompt.Value;
            clone.Prompt.Ufe = (UnitFormulaErr)Prompt.Ufe.Clone();
            clone.Calendar.Value = Calendar.Value;
            clone.Calendar.Ufe = (UnitFormulaErr)Calendar.Ufe.Clone();
            clone.Format.Value = Format.Value;
            clone.Format.Ufe = (UnitFormulaErr)Format.Ufe.Clone();
            clone.Invisible.Value = Invisible.Value;
            clone.Invisible.Ufe = (UnitFormulaErr)Invisible.Ufe.Clone();
            clone.Label.Value = Label.Value;
            clone.Label.Ufev = (UnitFormulaErrV)Label.Ufev.Clone();
            clone.LangID.Value = LangID.Value;
            clone.LangID.Ufe = (UnitFormulaErr)LangID.Ufe.Clone();
            clone.SortKey.Value = SortKey.Value;
            clone.SortKey.Ufe = (UnitFormulaErr)SortKey.Ufe.Clone();
            clone.Value.Val = Value.Val;
            clone.Value.Ufev = (UnitFormulaErrV)Value.Ufev.Clone();
            clone.Type.Value = Type.Value;
            clone.Type.Ufe = (UnitFormulaErr)Type.Ufe.Clone();
            clone.Verify.Value = Verify.Value;
            clone.Verify.Ufe = (UnitFormulaErr)Verify.Ufe.Clone();
            clone.IX = this.IX;
            return clone;
        }

        #endregion
	}
}
