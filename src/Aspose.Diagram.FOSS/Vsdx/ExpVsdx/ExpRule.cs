namespace Aspose.Diagram.OpenXML
{
    class ExpRule
    {
        private Rule m_rule;
        private XmlTextWriter m_writer;
        internal ExpRule(Rule rule, XmlTextWriter writer)
        {
            m_rule = rule;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(ValidationConst.Rule);
            WriteAttributes();
            WriteRuleFilter();
            WriteRuleSet();
            m_writer.WriteEndElement();
        }
        internal void WriteAttributes()
        {
            m_writer.WriteAttribute(ValidationConst.ID, m_rule.ID);
            m_writer.WriteAttributeString(ValidationConst.NameU, m_rule.NameU);
            m_writer.WriteAttributeString(ValidationConst.Category, m_rule.Category);
            m_writer.WriteAttributeString(ValidationConst.Description, m_rule.Description);
            m_writer.WriteAttribute(ValidationConst.RuleTarget, (int)m_rule.RuleTarget);
            m_writer.WriteBoolAttribute(ValidationConst.Ignored, m_rule.Ignored);
        }
        internal void WriteRuleFilter()
        {
            if (m_rule.RuleFilter.Value != ShareConst.Empty)
            {
                m_writer.WriteStartElement(ValidationConst.RuleFilter);
                m_writer.WriteAttributeString(ValidationConst.Formula, m_rule.RuleFilter.Formula);
                m_writer.WriteString(m_rule.RuleFilter.Value);
                m_writer.WriteEndElement();
            }
        }
        internal void WriteRuleSet()
        {
            if (m_rule.RuleTest.Value != ShareConst.Empty)
            {
                m_writer.WriteStartElement(ValidationConst.RuleSet);
                m_writer.WriteAttributeString(ValidationConst.Formula, m_rule.RuleTest.Formula);
                m_writer.WriteString(m_rule.RuleTest.Value);
                m_writer.WriteEndElement();
            }
        }
       
    }
}
