namespace Aspose.Diagram
{

    /// <summary>
    /// Rule value.
    /// </summary>
    public class RuleValue
    {

        #region Private Fields
        private string m_Formula;
        private string m_Value;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="formula"></param>
        /// <param name="value"></param>
        public RuleValue(string formula, string value)
        {
            m_Formula = formula;
            m_Value = value;
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.Empty && m_Formula == ShareConst.Empty; }
        }

        /// <summary>
        /// Represents the element's formula. This attribute can contain one of the following strings: "someFormula" if the formula exists locally, "No Formula" if the formula is locally deleted or blocked, or "Inh" if the formula is inherited. If the attribute is not present, the element's formula is a simple constant. 
        /// </summary>
        public string Formula
        {
            get { return m_Formula; }
            set { m_Formula = value; }
        }
        /// <summary>
        /// Rule value.
        /// </summary>
        public string Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }

        #endregion
    }

}
