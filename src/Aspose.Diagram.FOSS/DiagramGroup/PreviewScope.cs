using System;


namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies whether the document includes a preview, and, if so, whether the preview shows only the first page or all the pages in the document.
    /// </summary>
    public class PreviewScope : ICloneable
    {

        #region Private Fields

        private PreviewScopeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public PreviewScope(PreviewScopeValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return m_Value == PreviewScopeValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies whether the document includes a preview, and, if so, whether the preview shows only the first page or all the pages in the document.
        /// </summary>
        public PreviewScopeValue Value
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
            if (value is PreviewScope)
            {
                PreviewScope obj = (PreviewScope)value;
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
            PreviewScope copy = new PreviewScope(this.m_Value);
            copy.m_Ufe = (UnitFormulaErr)this.m_Ufe.Clone();
            return copy;
        }

        #endregion

    }
}
