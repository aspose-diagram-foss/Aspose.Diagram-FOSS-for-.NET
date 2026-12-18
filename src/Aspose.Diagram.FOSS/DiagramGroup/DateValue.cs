using System;


namespace Aspose.Diagram
{


    /// <summary>
    /// Date and time value.
    /// </summary>
    public class DateValue
    {

        #region Private Fields

        private DateTime m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public DateValue(DateTime value, MeasureConst unit)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(unit, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.DateDefault && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Date and time value.
        /// </summary>
        public DateTime Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }

        /// <summary>
        /// Attributes of an element.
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
            if (value is DateValue)
            {
                DateValue dateValue = (DateValue)value;
                ret = (m_Value == dateValue.m_Value) && (m_Ufe.Equals(dateValue.m_Ufe));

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

        #region Private Fields
        #endregion

        #region Constructors
        #endregion

        #region Public Properties
        #endregion

        #region Public Methods
        #endregion

    }

}
