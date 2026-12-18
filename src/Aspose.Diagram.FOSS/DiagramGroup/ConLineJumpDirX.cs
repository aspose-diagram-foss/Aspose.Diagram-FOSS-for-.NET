namespace Aspose.Diagram
{

    /// <summary>
    /// Determines the line jump direction for line jumps occurring on a horizontal segment of a dynamic connector.
    /// </summary>
    public class ConLineJumpDirX
    {

        #region Private Fields

        private ConLineJumpDirXValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public ConLineJumpDirX(ConLineJumpDirXValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ConLineJumpDirXValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Determines the line jump direction for line jumps occurring on a horizontal segment of a dynamic connector.
        /// </summary>
        public ConLineJumpDirXValue Value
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
            if (value is ConLineJumpDirX)
            {
                ConLineJumpDirX obj = (ConLineJumpDirX)value;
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
