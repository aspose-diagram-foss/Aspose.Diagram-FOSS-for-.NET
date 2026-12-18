namespace Aspose.Diagram.OpenXML
{
    class ExpRuleSet
    {
        private RuleSet m_RuleSet;
        private XmlTextWriter m_writer;
        internal ExpRuleSet(RuleSet ruleset, XmlTextWriter writer)
        {
            m_RuleSet = ruleset;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(ValidationConst.RuleSet);
            WriteAttributes();
            WriteRuleSetFlags();
            WriteRule();
            m_writer.WriteEndElement();
        }
        internal void WriteAttributes()
        {
            m_writer.WriteAttribute(ValidationConst.ID, m_RuleSet.ID);
            m_writer.WriteAttributeString(ValidationConst.NameU, m_RuleSet.NameU);
            m_writer.WriteAttributeString(ValidationConst.Name, m_RuleSet.Name);
            m_writer.WriteAttributeString(ValidationConst.Description, m_RuleSet.Description);
            m_writer.WriteBoolAttribute(ValidationConst.Enabled, m_RuleSet.Enabled);
        }
        internal void WriteRuleSetFlags()
        {
            if (m_RuleSet.RuleSetFlags != ShareConst.BoolDefault)
            {
                m_writer.WriteStartElement(ValidationConst.RuleSetFlags);
                m_writer.WriteBoolAttribute(ValidationConst.Hidden, m_RuleSet.RuleSetFlags);
                m_writer.WriteEndElement();
            }
        }
        internal void WriteRule()
        {
            foreach (Rule rule in m_RuleSet.Rules)
            {
                ExpRule expRule = new ExpRule(rule, m_writer);
                expRule.Write();
            }
        }       
    }
}
