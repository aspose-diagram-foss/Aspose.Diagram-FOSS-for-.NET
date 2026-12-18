namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the line pattern of the shape.
    /// </summary>
    public class LinePattern
    {

        #region Private Fields

        private LinePatternValue m_Value;
        private UnitFormulaErr m_Ufe;
        private bool m_isThemed = false;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public LinePattern(LinePatternValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == LinePatternValue.Undefined && m_Ufe.IsDefault && !m_isThemed; }
        }

        public bool IsThemed
        {
            get { return m_isThemed || m_Ufe.F == "THEMEVAL()"; }
            set { m_isThemed = value; }
        }
        /// <summary>
        /// Specifies the line pattern of the shape.
        /// </summary>
        public LinePatternValue Value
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
            if (value is LinePattern)
            {
                LinePattern obj = (LinePattern)value;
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





    } 
}
