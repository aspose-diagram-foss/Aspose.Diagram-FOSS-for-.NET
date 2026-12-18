namespace Aspose.Diagram
{
    /// <summary>
    /// Determines whether a connector jumps when two connectors cross.
    /// </summary>
    public class ConLineJumpCode
    {

        #region Private Fields

        private ConLineJumpCodeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public ConLineJumpCode(ConLineJumpCodeValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ConLineJumpCodeValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Determines whether a connector jumps when two connectors cross.
        /// </summary>
        public ConLineJumpCodeValue Value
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
            if (value is ConLineJumpCode)
            {
                ConLineJumpCode obj = (ConLineJumpCode)value;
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
