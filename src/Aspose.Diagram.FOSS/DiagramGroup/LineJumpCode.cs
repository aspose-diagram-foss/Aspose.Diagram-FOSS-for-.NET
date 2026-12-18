namespace Aspose.Diagram
{

    /// <summary>
    /// Determines the dynamic connectors to which you want to add jumps.
    /// </summary>
    public class LineJumpCode
    {

        #region Private Fields

        private LineJumpCodeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public LineJumpCode(LineJumpCodeValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return m_Value == LineJumpCodeValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Determines the dynamic connectors to which you want to add jumps.
        /// </summary>
        public LineJumpCodeValue Value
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
            if (value is LineJumpCode)
            {
                LineJumpCode obj = (LineJumpCode)value;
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
