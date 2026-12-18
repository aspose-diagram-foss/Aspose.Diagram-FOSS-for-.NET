using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// Value of property.
    /// </summary>
    public class CustomValue
    {
        #region Private field
        private string m_ValueString;
        private bool m_ValueBool;
        private DateTime m_ValueDate;
        private double m_ValueNumber;
        #endregion

        #region Public properties
        /// <summary>
        /// String value.
        /// </summary>
        public string ValueString
        {
            get { return m_ValueString; }
            set { m_ValueString = value; }
        }
        /// <summary>
        /// Boolean value.
        /// </summary>
        public bool ValueBool
        {
            get { return m_ValueBool; }
            set { m_ValueBool = value; }
        }
        /// <summary>
        /// Date and time value.
        /// </summary>
        public DateTime ValueDate
        {
            get { return m_ValueDate; }
            set { m_ValueDate = value; }
        }
        /// <summary>
        /// Number value.
        /// </summary>
        public double ValueNumber
        {
            get { return m_ValueNumber; }
            set { m_ValueNumber = value; }
        }
        #endregion
    }
}
