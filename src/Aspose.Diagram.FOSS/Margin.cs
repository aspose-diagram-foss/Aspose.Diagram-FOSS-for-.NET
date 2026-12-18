namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the margin.
    /// </summary>
    public class Margin
    {

        #region Private Fields
        private MeasureConst m_Unit;
        private double m_Value;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public Margin(double value, MeasureConst unit)
        {
            m_Value = value;
            m_Unit = unit;
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.DoubleDefault && m_Unit == MeasureConst.Undefined; }
        }

        /// <summary>
        /// Represents a unit of measure. The default is DP.
        /// </summary>
        public MeasureConst Unit
        {
            get { return m_Unit; }
            set { m_Unit = value; }
        }
        /// <summary>
        /// Specifies the margin.
        /// </summary>
        public double Value
        {
            get { return m_Value; }
            set { m_Value = value; }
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
            if (value is Margin)
            {
                Margin margin = (Margin)value;
                ret = (m_Value == margin.Value) && (m_Unit == margin.Unit);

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
