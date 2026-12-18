namespace Aspose.Diagram
{


    /// <summary>
    /// Specifies the type of visual feedback provided to users when they drag a connector.
    /// When the mouse button is released, the resulting connector shape is not affected by this setting. This element does not apply to routable connectors.
    /// </summary>
    public class DynFeedback
    {

        #region Private Fields

        private DynFeedbackValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public DynFeedback(DynFeedbackValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == DynFeedbackValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies the type of visual feedback provided to users when they drag a connector.
        /// When the mouse button is released, the resulting connector shape is not affected by this setting. This element does not apply to routable connectors.
        /// </summary>
        public DynFeedbackValue Value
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
            if (value is DynFeedback)
            {
                DynFeedback obj = (DynFeedback)value;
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




    }
}
