namespace Aspose.Diagram
{


    /// <summary>
    /// String value.
    /// </summary>
    public class Str2Value : StrValue
    {
        #region Private Fields
        private UnitFormulaErrV m_Ufev;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public Str2Value(string value)
            : this(value, new UnitFormulaErrV(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty, ShareConst.Empty))
        {
        }
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ufev"></param>
        public Str2Value(string value, UnitFormulaErrV ufev)
            : base(value, ufev)
        {
            m_Ufev = ufev;
        }
        #endregion

        #region Public Properties
        internal override bool IsDefault
        {
            get { return Value == ShareConst.Empty && Ufev.IsDefault; }
        }

        /// <summary>
        /// Attributes of an element.
        /// </summary>
        public UnitFormulaErrV Ufev
        {
            get { return m_Ufev; }
            set { m_Ufev = value; }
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
            if (value is Str2Value)
            {
                Str2Value str2Value = (Str2Value)value;
                ret = (Value == str2Value.Value) && (Ufev.Equals(str2Value.Ufev));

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
