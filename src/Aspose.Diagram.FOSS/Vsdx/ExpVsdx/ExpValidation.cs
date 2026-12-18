using System;

namespace Aspose.Diagram.OpenXML
{
    /// <summary>
    /// Write Validation for vsdx
    /// </summary>
    class ExpValidation
    {
        private Validation m_validation;

        internal ExpValidation(Validation validation)
        {
            m_validation = validation;
        }
        internal void Write(XmlTextWriter writer)
        {

            writer.WriteStartDocument(false);

            writer.WriteStartElement("Validation");
            
            WriteValidationProperties(writer);
            WriteRuleSets(writer);
            WriteIssues(writer);

            writer.WriteEndElement(); // end of root element
            writer.WriteEndDocument();

            writer.Flush();
        }
        private void WriteValidationProperties(XmlTextWriter writer)
        {
            DateTime lastValidated = m_validation.ValidationProperties.LastValidated;
            BOOL showIgnored = m_validation.ValidationProperties.ShowIgnored;
            if (lastValidated != ShareConst.DateDefault || showIgnored != ShareConst.BoolDefault)
            {
                writer.WriteStartElement(ValidationConst.ValidationProperties);
                writer.WriteAttributeDate(ValidationConst.LastValidated, lastValidated);
                writer.WriteBoolAttribute(ValidationConst.ShowIgnored, showIgnored);
                writer.WriteEndElement();
            }
        }

        private void WriteRuleSets(XmlTextWriter writer)
        {
            if (!m_validation.RuleSets.IsDefault)
            {
                writer.WriteStartElement(ValidationConst.RuleSets);
                WriteRuleSet(writer);
                writer.WriteEndElement();
            }
        }
        public void WriteRuleSet(XmlTextWriter writer)
        {
            foreach (RuleSet ruleSet in m_validation.RuleSets)
            {
                ExpRuleSet expRuleSet = new ExpRuleSet(ruleSet, writer);
                expRuleSet.Write();
            }
        }


        private void WriteIssues(XmlTextWriter writer)
        {
            if (!m_validation.Issues.IsDefault)
            {
                writer.WriteStartElement(ValidationConst.Issues);
                WriteIssue(writer);
                writer.WriteEndElement();
            }
        }
        public void WriteIssue(XmlTextWriter writer)
        {
            foreach (Issue issue in m_validation.Issues)
            {
                ExpIssue expIssue = new ExpIssue(issue, writer);
                expIssue.Write();
            }
        }

    }
}
