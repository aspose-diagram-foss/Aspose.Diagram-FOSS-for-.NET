namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies the line jump style for all connectors on the drawing page that don't have a local line jump style.
    /// </summary>
    public class LineJumpStyle
    {

        #region Private Fields

        private LineJumpStyleValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public LineJumpStyle(LineJumpStyleValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == LineJumpStyleValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies the line jump style for all connectors on the drawing page that don't have a local line jump style.
        /// </summary>
        public LineJumpStyleValue Value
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
            if (value is LineJumpStyle)
            {
                LineJumpStyle obj = (LineJumpStyle)value;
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
