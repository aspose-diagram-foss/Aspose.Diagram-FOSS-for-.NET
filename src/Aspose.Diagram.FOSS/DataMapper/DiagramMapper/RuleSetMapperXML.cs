namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for  RuleSet class (XML).
	/// </summary>
    internal class  RuleSetMapperXML : XMLMapper
	{

		#region Private fields
        private  RuleSet m_RuleSet;
	    private XMLHelper m_xmlHelper;
		#endregion

		#region Public Constructors 
        public  RuleSetMapperXML(RuleSet  ruleSet, XMLHelper xmlHelper)
            : base(ruleSet.Node, xmlHelper)
		{
            m_RuleSet =  ruleSet;
            m_xmlHelper = xmlHelper;
		}
		#endregion

		#region Protected methods

        protected override void ReadAttributes()
        {
            m_RuleSet.ID = XmlHelperR.ReadAttributeLong(ValidationConst.ID, m_RuleSet.ID);
            m_RuleSet.NameU = XmlHelperR.ReadAttribute(ValidationConst.NameU, m_RuleSet.NameU);
            m_RuleSet.Name = XmlHelperR.ReadAttribute(ValidationConst.Name, m_RuleSet.Name);
            m_RuleSet.Description = XmlHelperR.ReadAttribute(ValidationConst.Description, m_RuleSet.Description);
            m_RuleSet.Enabled = XmlHelperR.ReadAttributeBool(ValidationConst.Enabled, m_RuleSet.Enabled);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();

            while (XmlHelperR.ReadElement(element, ValidationConst.RuleSet))//some element exist 
            {
                switch (element.Value)
                {
                    case ValidationConst.RuleSetFlags:
                        LoadRuleSetFlags();
                        break;
                    case ValidationConst.Rule:
                        LoadRule();
                        break;
                }
            }
        }
        protected override void SaveChildElements()
        {
            SaveRuleSetFlags(ValidationConst.RuleSetFlags);
            SaveRule(ValidationConst.Rule);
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
            XmlHelperW.WriteAttribute(ValidationConst.ID, m_RuleSet.ID);
            XmlHelperW.WriteAttribute(ValidationConst.NameU, m_RuleSet.NameU);
            XmlHelperW.WriteAttribute(ValidationConst.Name, m_RuleSet.Name);
            XmlHelperW.WriteAttribute(ValidationConst.Description, m_RuleSet.Description);
            XmlHelperW.WriteAttributeBool(ValidationConst.Enabled, m_RuleSet.Enabled);
        }
        #endregion

        #region Private Methods
        public void LoadRuleSetFlags()
        {
            m_RuleSet.RuleSetFlags = XmlHelperR.ReadAttributeBool(ValidationConst.Hidden, m_RuleSet.RuleSetFlags); 
        }
        public void LoadRule()
        {
            Rule rule = new Rule(m_RuleSet.Node);
            new RuleMapperXML(rule, m_xmlHelper).Load();
            m_RuleSet.Rules.Add(rule);
        }

        public void SaveRuleSetFlags(string element)
        {
            if (m_RuleSet.RuleSetFlags != ShareConst.BoolDefault)
            {
                XmlHelperW.WriteElementStart(element, Ns.Ns2010);
                XmlHelperW.WriteAttributeBool(ValidationConst.Hidden, m_RuleSet.RuleSetFlags);
                XmlHelperW.WriteElementEnd();
            }

        }
        public void SaveRule(string element)
        {
            foreach (Rule rule in m_RuleSet.Rules)
                new RuleMapperXML(rule, m_xmlHelper).Save();
        }

		#endregion

	}
}
