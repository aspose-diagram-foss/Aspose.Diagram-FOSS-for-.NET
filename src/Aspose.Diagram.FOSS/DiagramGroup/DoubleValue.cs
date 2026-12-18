using System;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram
{

    /// <summary>
    /// Double value
    /// </summary>
    public class DoubleValue : ICloneable
    {
        #region Public Fields
        private bool m_isThemed;
        private double m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public DoubleValue(double value, MeasureConst unit)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(unit, ShareConst.Empty, ShareConst.Empty);
            //convert to inch
            switch (unit)
            {
                case MeasureConst.Undefined:

                    break;

                case MeasureConst.CM:
                    m_Value /= (ConvertUtilCore.MmPerInch/10);
                    break;
            
                case MeasureConst.F_I:
                case MeasureConst.FT:
                    m_Value /= ConvertUtilCore.FeetPerInch;
                    break;
                case MeasureConst.IN:

                    break;
                case MeasureConst.IN_F:

                    break;
                case MeasureConst.KM:
                    m_Value = m_Value /ConvertUtilCore.MmPerInch * 1000 * 1000;
                    break;
                case MeasureConst.M:
                    m_Value = m_Value / ConvertUtilCore.MmPerInch * 1000;
                    break;
                case MeasureConst.MI:

                    break;
                case MeasureConst.MI_F:

                    break;
                case MeasureConst.MM:
                    m_Value /= ConvertUtilCore.MmPerInch;
                    break;

                case MeasureConst.P_PT:
                case MeasureConst.PT:
                    m_Value = ConvertUtilCore.PointToInch(m_Value);
                    break;

                case MeasureConst.YD:

                    break;
                case MeasureConst.AD:

                    break;
                case MeasureConst.AM:

                    break;
                case MeasureConst.AS:

                    break;
                case MeasureConst.DA:

                    break;
                case MeasureConst.DEG:

                    break;
                case MeasureConst.RAD:

                    break;
                case MeasureConst.DE:

                    break;
                case MeasureConst.ED:

                    break;
                case MeasureConst.EH:

                    break;
                case MeasureConst.EM:

                    break;
                case MeasureConst.ES:

                    break;
                case MeasureConst.EW:

                    break;
                case MeasureConst.DATE:

                    break;
                case MeasureConst.BOOL:

                    break;
         
            
                default:
                    break;
            }
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        public DoubleValue()
        {

        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.DoubleDefault && Ufe.IsDefault && !m_isThemed; }
        }

        /// <summary>
        /// Double value.
        /// </summary>
        public double Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }

        public bool IsThemed
        {
            get { return m_isThemed || (m_Ufe != null && m_Ufe.F == "THEMEVAL()"); }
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
            if (value is DoubleValue)
            {
                DoubleValue doubleValue = (DoubleValue)value;
                ret = (Math.Round(m_Value, 5) == Math.Round(doubleValue.m_Value, 5)) && (Ufe.Equals(doubleValue.Ufe));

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
