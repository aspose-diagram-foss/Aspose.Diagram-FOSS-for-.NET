using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Warning info
    /// </summary>
    public class WarningInfo
    {
        private WarningType m_WarningType;
        private String m_Description;

        /// <summary>
        /// Create warning info.
        /// </summary>
        /// <param name="warningType">warning type</param>
        /// <param name="description">warning description</param>
        public WarningInfo(WarningType warningType, String description)
        {
            m_WarningType = warningType;
            m_Description = description;
        }

        /// <summary>
        /// Get warning type.
        /// </summary>
        public WarningType WarningType
        {
            get { return m_WarningType; }
        }

        /// <summary>
        /// Get description of warning info.
        /// </summary>
        public String Description
        {
            get { return m_Description; }
        }
    }
}
