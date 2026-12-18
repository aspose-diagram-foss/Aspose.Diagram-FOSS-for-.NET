using System;

namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Validation class (XML).
	/// </summary>
    internal class ValidationMapperXML : XMLMapper
	{

		#region Private fields
        private Validation m_Validation;
	    private XMLHelper m_xmlHelper;
		#endregion

		#region Public Constructors 
        public ValidationMapperXML(Validation validation, XMLHelper xmlHelper)
            : base(validation.Node, xmlHelper)
		{
            m_Validation = validation;
            m_xmlHelper = xmlHelper;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();

            while (XmlHelperR.ReadElement(element, DiagramConst.Validation))//some element exist 
            {
                switch (element.Value)
                {
                    case ValidationConst.ValidationProperties:
                        LoadValidationProperties();
                        break;
                    case ValidationConst.RuleSet:
                        LoadRuleSet();
                        break;
                    case ValidationConst.Issue:
                        LoadIssue();
                        break;
                }
            }
        }
        protected override void SaveChildElements()
        {
            SaveValidationProperties(ValidationConst.ValidationProperties);
            SaveRuleSets(ValidationConst.RuleSets);
            SaveIssues(ValidationConst.Issues);
        }

        public override void Save()
        {
            if (!Node.IsDefault)
            {
                XmlHelperW.WriteElementStart(Node.NodeName, Ns.Ns2010);
                SaveAttributes();
                SaveChildElements();
                XmlHelperW.WriteElementEnd();
            }
        }

		#endregion

		#region Private methods

        #region Load
        public void LoadValidationProperties()
        {
            m_Validation.ValidationProperties.LastValidated = XmlHelperR.ReadAttributeDateTime(ValidationConst.LastValidated, m_Validation.ValidationProperties.LastValidated);
            m_Validation.ValidationProperties.ShowIgnored = XmlHelperR.ReadAttributeBool(ValidationConst.ShowIgnored, m_Validation.ValidationProperties.ShowIgnored); 

        }
        public void LoadRuleSets()
        {

        }
        public void LoadRuleSet()
        {
            RuleSet ruleSet = new RuleSet(m_Validation.RuleSets.Node);
            new RuleSetMapperXML(ruleSet, m_xmlHelper).Load();
            m_Validation.RuleSets.Add(ruleSet);
        }
        
        public void LoadIssues()
        {

        }
        public void LoadIssue()
        {
            Issue issue = new Issue(m_Validation.Issues.Node);
            new IssueMapperXML(issue, m_xmlHelper).Load();
            m_Validation.Issues.Add(issue);
        }

		#endregion

        #region Save
        public void SaveValidationProperties(string element)
        {
            DateTime lastValidated = m_Validation.ValidationProperties.LastValidated;
            BOOL showIgnored = m_Validation.ValidationProperties.ShowIgnored;
            if (lastValidated != ShareConst.DateDefault || showIgnored != ShareConst.BoolDefault)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                XmlHelperW.WriteAttribute(ValidationConst.LastValidated, lastValidated);
                XmlHelperW.WriteAttributeBool(ValidationConst.ShowIgnored, showIgnored);
                XmlHelperW.WriteElementEnd();
            }
        }
        public void SaveRuleSets(string element)
        {
            if (!m_Validation.RuleSets.IsDefault)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                SaveRuleSet();
                XmlHelperW.WriteElementEnd();
            }

        }
        public void SaveRuleSet()
        {
            foreach (RuleSet ruleSet in m_Validation.RuleSets)
                new RuleSetMapperXML(ruleSet, m_xmlHelper).Save();
        }

        public void SaveIssues(string element)
        {
            if (!m_Validation.Issues.IsDefault)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                SaveIssue();
                XmlHelperW.WriteElementEnd();
            }
        }
        public void SaveIssue()
        {
            foreach (Issue issue in m_Validation.Issues)
                new IssueMapperXML(issue, m_xmlHelper).Save();

        }

        #endregion

        #endregion
    }
}
