namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for  IssueSet class (XML).
	/// </summary>
    internal class  IssueMapperXML : XMLMapper
	{

		#region Private fields
        private  Issue m_Issue;
		#endregion

		#region Public Constructors 
        public  IssueMapperXML(Issue  issue, XMLHelper xmlHelper)
            : base(issue.Node, xmlHelper)
		{
            m_Issue =  issue;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();

            while (XmlHelperR.ReadElement(element, ValidationConst.Issue))//some element exist 
            {
                switch (element.Value)
                {
                    case ValidationConst.IssueTarget:
                        LoadIssueTarget();
                        break;
                    case ValidationConst.RuleInfo:
                        LoadRuleInfo();
                        break;
                }
            }
        }

        protected override void SaveChildElements()
        {
            SaveIssueTarget(ValidationConst.IssueTarget);
            SaveRuleInfo(ValidationConst.RuleInfo);
        }
        protected override void ReadAttributes()
        {
            m_Issue.ID = XmlHelperR.ReadAttributeLong(ValidationConst.ID, m_Issue.ID);
            m_Issue.Ignored = XmlHelperR.ReadAttributeBool(ValidationConst.Ignored, m_Issue.Ignored); 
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
            XmlHelperW.WriteAttribute(ValidationConst.ID, m_Issue.ID);
            XmlHelperW.WriteAttributeBool(ValidationConst.Ignored, m_Issue.Ignored);
        }

		#endregion

        #region Private Methods

        public void LoadIssueTarget()
        {
            m_Issue.IssueTarget.PageId = XmlHelperR.ReadAttributeLong(ValidationConst.PageID, m_Issue.IssueTarget.PageId);
            m_Issue.IssueTarget.ShapeId = XmlHelperR.ReadAttributeLong(ValidationConst.ShapeID, m_Issue.IssueTarget.ShapeId); 

        }
        public void LoadRuleInfo()
        {
            m_Issue.RuleInfo.RuleSetId = XmlHelperR.ReadAttributeLong(ValidationConst.RuleSetID, m_Issue.RuleInfo.RuleSetId);
            m_Issue.RuleInfo.RuleId = XmlHelperR.ReadAttributeLong(ValidationConst.RuleID, m_Issue.RuleInfo.RuleId); 

        }

        public void SaveIssueTarget(string element)
        {
            if (!m_Issue.IssueTarget.IsDefault)
            {
                XmlHelperW.WriteElementStart(ValidationConst.IssueTarget, Ns.Ns2010);
                XmlHelperW.WriteAttribute(ValidationConst.PageID, m_Issue.IssueTarget.PageId);
                XmlHelperW.WriteAttribute(ValidationConst.ShapeID, m_Issue.IssueTarget.ShapeId);
                XmlHelperW.WriteElementEnd();
            }

        }
        public void SaveRuleInfo(string element)
        {
            if (!m_Issue.RuleInfo.IsDefault)
            {
                XmlHelperW.WriteElementStart(ValidationConst.RuleInfo, Ns.Ns2010);
                XmlHelperW.WriteAttribute(ValidationConst.RuleSetID, m_Issue.RuleInfo.RuleSetId);
                XmlHelperW.WriteAttribute(ValidationConst.RuleID, m_Issue.RuleInfo.RuleId);
                XmlHelperW.WriteElementEnd();
            }
        }
        #endregion

	}
}
