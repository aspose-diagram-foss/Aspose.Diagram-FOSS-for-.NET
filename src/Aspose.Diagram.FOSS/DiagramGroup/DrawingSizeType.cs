using System;


namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies the drawing size of a page.
    /// </summary>
    public class DrawingSizeType : ICloneable
    {

        #region Private Fields
        private DrawingSizeTypeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public DrawingSizeType(DrawingSizeTypeValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return m_Value == DrawingSizeTypeValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies the drawing size of a page.
        /// </summary>
        public DrawingSizeTypeValue Value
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
            if (value is DrawingSizeType)
            {
                DrawingSizeType obj = (DrawingSizeType)value;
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
            DrawingSizeType copy = new DrawingSizeType(this.m_Value);
            copy.m_Ufe = (UnitFormulaErr)this.m_Ufe.Clone();
            return copy;
        }

        #endregion
    }
}
