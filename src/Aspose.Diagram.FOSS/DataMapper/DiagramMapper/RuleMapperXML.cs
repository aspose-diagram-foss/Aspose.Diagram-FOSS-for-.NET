namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for  Rule class (XML).
	/// </summary>
    internal class  RuleMapperXML : XMLMapper
	{

		#region Private fields
        private  Rule m_Rule;
		#endregion

		#region Public Constructors 
        public  RuleMapperXML(Rule  rule, XMLHelper xmlHelper)
            : base(rule.Node, xmlHelper)
		{
            m_Rule =  rule;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();

            while (XmlHelperR.ReadElement(element, ValidationConst.Rule))//some element exist 
            {
                switch (element.Value)
                {
                    case ValidationConst.RuleFilter:
                        LoadRuleFilter();
                        break;
                    case ValidationConst.RuleTest:
                        LoadRuleTest();
                        break;
                }
            }
        }
        protected override void SaveChildElements()
        {
            SaveRuleFilter(ValidationConst.RuleFilter);
            SaveRuleTest(ValidationConst.RuleTest);
        }

        protected override void ReadAttributes()
        {
            m_Rule.ID = XmlHelperR.ReadAttributeLong(ValidationConst.ID, m_Rule.ID);
            m_Rule.NameU = XmlHelperR.ReadAttribute(ValidationConst.NameU, m_Rule.NameU);
            m_Rule.Category = XmlHelperR.ReadAttribute(ValidationConst.Category, m_Rule.Category);
            m_Rule.Description = XmlHelperR.ReadAttribute(ValidationConst.Description, m_Rule.Description);
            m_Rule.RuleTarget = (VisRuleTargetsValue)XmlHelperR.ReadAttributeInt(ValidationConst.RuleTarget, (int)m_Rule.RuleTarget);
            m_Rule.Ignored = XmlHelperR.ReadAttributeBool(ValidationConst.Ignored, m_Rule.Ignored); 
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

        protected override void SaveAttributes()
        {
            XmlHelperW.WriteAttribute(ValidationConst.ID, m_Rule.ID);
            XmlHelperW.WriteAttribute(ValidationConst.NameU, m_Rule.NameU);
            XmlHelperW.WriteAttribute(ValidationConst.Category, m_Rule.Category);
            XmlHelperW.WriteAttribute(ValidationConst.Description, m_Rule.Description);
            XmlHelperW.WriteAttribute(ValidationConst.RuleTarget, (int)m_Rule.RuleTarget);
            XmlHelperW.WriteAttributeBool(ValidationConst.Ignored, m_Rule.Ignored);
        }

		#endregion

        #region Private Methods
        public void LoadRuleFilter()
        {
            m_Rule.RuleFilter.Formula = XmlHelperR.ReadAttribute(ValidationConst.Formula, m_Rule.RuleFilter.Formula);
            m_Rule.RuleFilter.Value = XmlHelperR.ReadTextValue();

        }
        public void LoadRuleTest()
        {
            m_Rule.RuleTest.Formula = XmlHelperR.ReadAttribute(ValidationConst.Formula, m_Rule.RuleTest.Formula);
            m_Rule.RuleTest.Value = XmlHelperR.ReadTextValue();
        }

        public void SaveRuleFilter(string element)
        {
            if (m_Rule.RuleFilter.Value != ShareConst.Empty)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                XmlHelperW.WriteAttribute(ValidationConst.Formula, m_Rule.RuleFilter.Formula);
                XmlHelperW.WriteElementValue(m_Rule.RuleFilter.Value);
                XmlHelperW.WriteElementEnd();
            }
        }
        public void SaveRuleTest(string element)
        {
            if (m_Rule.RuleTest.Value != ShareConst.Empty)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                XmlHelperW.WriteAttribute(ValidationConst.Formula, m_Rule.RuleTest.Formula);
                XmlHelperW.WriteElementValue(m_Rule.RuleTest.Value);
                XmlHelperW.WriteElementEnd();
            }
        }
        #endregion
	}
}
