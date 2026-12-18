namespace Aspose.Diagram
{

    /// <summary>
    /// Text of the shape
    /// </summary>
    public class Txt : FormatTxt
    {
        #region Private Fields
        private string m_value;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="value">Text of the shape.</param>
        public Txt(string value)
        {
            m_value = value;
        }
        #endregion

        #region Public Properties

        /// <summary>
        /// Value
        /// </summary>
        public override string Value
        {
            get
            {
                return ReplaceTechChars(m_value);
            }
        }

        /// <summary>
        /// Contains the text of a shape.
        /// </summary>
        public string Text
        {
            get
            {
                return m_value;
            }
            set
            {
                m_value = value;
            }
        }

        #endregion

        #region Internal methods

        #endregion
    }
}
