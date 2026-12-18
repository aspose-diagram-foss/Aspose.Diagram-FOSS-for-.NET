namespace Aspose.Diagram
{
    /// <summary>
    /// Specified attributes of an element.
    /// </summary>
    public class UnitFormulaErrV : UnitFormulaErr
    {
        #region Private Fields
        private string m_V;
        #endregion

        #region Constructor
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="f"></param>
        /// <param name="err"></param>
        /// <param name="v"></param>
        public UnitFormulaErrV(MeasureConst unit, string f, string err, string v)
            : base(unit, f, err)
        {
            m_V = v;
        }
        #endregion

        #region Public Properties
        internal new bool IsDefault
        {
            get
            {
                return base.IsDefault &&
                       m_V == ShareConst.Empty;
            }
        }
        /// <summary>
        /// Represents the null string condition for a string cell value. In some cases it is helpful to distinguish between an empty string cell null and a null string cell value. This attribute is used to distinguish between these forms of an empty value. 
        /// </summary>
        public string V
        {
            get { return m_V; }
            set { m_V = value; }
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
            if (value is UnitFormulaErrV)
            {
                UnitFormulaErrV unitFormulaErrV = (UnitFormulaErrV)value;
                ret = (m_V == unitFormulaErrV.m_V) && (base.Equals(unitFormulaErrV));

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
        public new object Clone()
        {
            return base.Clone();
        }

        #endregion
    }

}
