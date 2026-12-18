namespace Aspose.Diagram
{
  
    /// <summary>
    /// Determines the calendar that is used for custom properties, text fields, and element formulas.
    /// </summary>
    public class Calendar
    {

        #region Private Fields

        private CalendarValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public Calendar(CalendarValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return m_Value == CalendarValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Determines the calendar that is used for custom properties, text fields, and element formulas.
        /// </summary>
        public CalendarValue Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }
        /// <summary>
        /// Specifies attributes of an element.
        /// </summary>
        public UnitFormulaErr Ufe
        {
            get { return m_Ufe; }
            set { m_Ufe = value; }
        }

        #endregion

        #region Public Methods
        /// <summary>
        /// Are objects equal.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool Equals(object value)
        {
            bool ret = false;
            if (value is Calendar)
            {
                Calendar obj = (Calendar)value;
                ret = (m_Value == obj.Value) && (m_Ufe.Equals(obj.Ufe));

            }
            return ret;
        }
        /// <summary>
        /// Serves as a hash function for a particular type.
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Calendar copy = new Calendar(CalendarValue.Undefined);
            copy.m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
            copy.m_Ufe = (UnitFormulaErr)this.m_Ufe.Clone();
            copy.m_Value = this.m_Value;
            return copy;

        }

        #endregion



    } 
}
