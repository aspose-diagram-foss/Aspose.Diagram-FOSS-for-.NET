namespace Aspose.Diagram
{

    /// <summary>
    /// Type specifies a data type for the text field value.
    /// </summary>
    public class TypeField
    {

        #region Private Fields

        private TypeFieldValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public TypeField(TypeFieldValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == TypeFieldValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Type specifies a data type for the text field value.
        /// </summary>
        public TypeFieldValue Value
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
            if (value is TypeField)
            {
                TypeField obj = (TypeField)value;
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
            TypeField copy = new TypeField(TypeFieldValue.Undefined);
            copy.m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
            copy.m_Ufe = (UnitFormulaErr)this.m_Ufe.Clone();
            copy.m_Value = this.m_Value;
            return copy;

        }

        #endregion
    }
}
