namespace Aspose.Diagram.OpenXML
{
    class ExpIssue
    {
        private Issue m_issue;
        private XmlTextWriter m_writer;
        internal ExpIssue(Issue issue, XmlTextWriter writer)
        {
            m_issue = issue;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(ValidationConst.Issue);
            WriteAttributes();
            WriteIssueTarget();
            WriteRuleInfo();
            m_writer.WriteEndElement();
        }
        internal void WriteAttributes()
        {
            m_writer.WriteAttribute(ValidationConst.ID, m_issue.ID);
            m_writer.WriteBoolAttribute(ValidationConst.Ignored, m_issue.Ignored);
        }
        internal void WriteIssueTarget()
        {
            if (!m_issue.IssueTarget.IsDefault)
            {
                m_writer.WriteStartElement(ValidationConst.IssueTarget);
                m_writer.WriteAttribute(ValidationConst.PageID, m_issue.IssueTarget.PageId);
                m_writer.WriteAttribute(ValidationConst.ShapeID, m_issue.IssueTarget.ShapeId);
                m_writer.WriteEndElement();
            }
        }
        internal void WriteRuleInfo()
        {
            if (!m_issue.RuleInfo.IsDefault)
            {
                m_writer.WriteStartElement(ValidationConst.RuleInfo);
                m_writer.WriteAttribute(ValidationConst.RuleSetID, m_issue.RuleInfo.RuleSetId);
                m_writer.WriteAttribute(ValidationConst.RuleID, m_issue.RuleInfo.RuleId);
                m_writer.WriteEndElement();
            }
        }

    }
}
