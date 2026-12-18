using System;
namespace Aspose.Diagram
{

    /// <summary>
    /// Encapsulates properties related to validation for the document.
    /// </summary>
    public class ValidationProperties
    {

        #region Private Fields
        private DateTime m_LastValidated;
        private BOOL m_ShowIgnored;
        #endregion

        #region Constructors

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="lastValidated"></param>
        /// <param name="showIgnored"></param>
        public ValidationProperties(DateTime lastValidated, BOOL showIgnored)
        {
            m_LastValidated = lastValidated;
            m_ShowIgnored = showIgnored;
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_LastValidated == ShareConst.DateDefault && m_ShowIgnored == ShareConst.BoolDefault; }
        }

        /// <summary>
        /// The date and time the document was last validated
        /// </summary>
        public DateTime LastValidated
        {
            get { return m_LastValidated; }
            set { m_LastValidated = value; }
        }

        /// <summary>
        /// Whether to show ignored validation issues in the Issues window.
        /// </summary>
        public BOOL ShowIgnored
        {
            get { return m_ShowIgnored; }
            set { m_ShowIgnored = value; }
        }
        #endregion
    }
}
