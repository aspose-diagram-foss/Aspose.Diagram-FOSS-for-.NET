using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
    /// <summary>
    /// String value
    /// </summary>
    public class StrValue : ICloneable
    {
        #region Private Fields

        private string m_Value = ShareConst.Empty;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public StrValue(string value)
            : this(value, new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty))
        {
        }
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ufe"></param>
        public StrValue(string value, UnitFormulaErr ufe)
        {
            m_Value = value;
            m_Ufe = ufe;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="ufe"></param>
        public StrValue(string value, MeasureConst unit)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(unit, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal virtual bool IsDefault
        {
            get { return m_Value == ShareConst.Empty && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// String value.
        /// </summary>
        public string Value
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
            if (value is StrValue)
            {
                StrValue strValue = (StrValue)value;
                ret = (m_Value == strValue.m_Value) && (m_Ufe.Equals(strValue.m_Ufe));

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
