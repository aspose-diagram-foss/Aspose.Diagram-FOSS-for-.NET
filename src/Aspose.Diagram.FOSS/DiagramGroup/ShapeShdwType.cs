namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the type of shadow for a shape. 
    /// </summary>
    public class ShapeShdwType
    {

        #region Private Fields

        private ShapeShdwTypeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public ShapeShdwType(ShapeShdwTypeValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShapeShdwTypeValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies the type of shadow for a shape. 
        /// </summary>
        public ShapeShdwTypeValue Value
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
            if (value is ShapeShdwType)
            {
                ShapeShdwType obj = (ShapeShdwType)value;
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
