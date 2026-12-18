using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies attributes of an element.
    /// </summary>
    public class UnitFormulaErr : ICloneable
    {
        #region Private Fields
        private MeasureConst m_Unit;
        private string m_F;
        private string m_Err;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="f"></param>
        /// <param name="err"></param>
        public UnitFormulaErr(MeasureConst unit, string f, string err)
        {
            m_Unit = unit;
            m_F = f;
            m_Err = err;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        public UnitFormulaErr()
        {

        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get
            {
                return m_Unit == MeasureConst.Undefined &&
                       (m_F == ShareConst.Empty || m_F == "Inh") &&
                       m_Err == ShareConst.Empty;
            }
        }

        /// <summary>
        /// Units of measure.
        /// </summary>
        public MeasureConst Unit
        {
            get { return m_Unit; }
            set { m_Unit = value; }
        }

        /// <summary>
        /// Represents the element's formula.
        /// </summary>
        public string F
        {
            get { return m_F; }
            set { m_F = value; }
        }

        /// <summary>
        /// Indicates that the formula evaluates to an error.
        /// </summary>
        public string Err
        {
            get { return m_Err; }
            set { m_Err = value; }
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
            if (value is UnitFormulaErr)
            {
                UnitFormulaErr unitFormulaErr = (UnitFormulaErr)value;
                ret = (m_Unit == unitFormulaErr.m_Unit) && (m_F == unitFormulaErr.m_F) && (m_Err == unitFormulaErr.m_Err);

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
