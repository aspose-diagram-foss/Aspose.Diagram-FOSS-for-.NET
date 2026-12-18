using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{


    /// <summary>
    /// Integer value
    /// </summary>
    public class IntValue : ICloneable
    {
        #region Private Fields
        private bool m_isThemed;
        private int m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public IntValue(int value, MeasureConst unit)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(unit, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.IntDefault && m_Ufe.IsDefault && !m_isThemed; }
        }
        /// <summary>
        /// Integer value.
        /// </summary>
        public int Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }

        public bool IsThemed
        {
            get { return m_isThemed || m_Ufe.F == "THEMEVAL()"; }
            set { m_isThemed = value; }
        }
        /// <summary>
        /// Attributes of an element.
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
            if (value is IntValue)
            {
                IntValue intValue = (IntValue)value;
                ret = (m_Value == intValue.m_Value) && (m_Ufe.Equals(intValue.m_Ufe));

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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
