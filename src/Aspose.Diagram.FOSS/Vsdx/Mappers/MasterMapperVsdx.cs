namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Master class (Vsdx).
    /// </summary>
    internal class MasterMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Master m_Master;
        private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public MasterMapperVsdx(Diagram diagram,Master master, VsdxXmlHelper xmlHelper)
            : base(master.Node, xmlHelper)
		{
            m_Master = master;
            m_diagram = diagram;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == PageSheetConst.PageSheet)
                {
                    LoadPageSheet();
                }
                else if (element.Value == VsdxConst.Rel)
                {
                    LoadRelId();
                }
                else if (element.Value == MasterConst.Icon)
                {
                    LoadIcon();
                }
            }
        }

        protected override void ReadAttributes()
        {
            m_Master.ID = XmlHelperR.ReadAttributeInt(MasterConst.ID, m_Master.ID);
            m_Master.BaseID = XmlHelperR.ReadAttributeGuid(MasterConst.BaseID, m_Master.BaseID);

            m_Master.UniqueID = XmlHelperR.ReadAttributeGuid(MasterConst.UniqueID, m_Master.UniqueID);
            m_Master.MatchByName = XmlHelperR.ReadAttributeBool(MasterConst.MatchByName, m_Master.MatchByName);

            m_Master.Name = XmlHelperR.ReadAttribute(MasterConst.Name, m_Master.Name);
            m_Master.NameU = XmlHelperR.ReadAttribute(MasterConst.NameU, m_Master.NameU);

            m_Master.IconSize = (IconSizeValue)XmlHelperR.ReadAttributeInt(MasterConst.IconSize, (int)m_Master.IconSize);
            m_Master.PatternFlags = XmlHelperR.ReadAttributeInt(MasterConst.PatternFlags, m_Master.PatternFlags);

            m_Master.Prompt = XmlHelperR.ReadAttribute(MasterConst.Prompt, m_Master.Prompt);
            m_Master.Hidden = XmlHelperR.ReadAttributeBool(MasterConst.Hidden, m_Master.Hidden);

            m_Master.IconUpdate = XmlHelperR.ReadAttributeBool(MasterConst.IconUpdate, m_Master.IconUpdate);
            m_Master.AlignName = (AlignNameValue)XmlHelperR.ReadAttributeInt(MasterConst.AlignName, (int)m_Master.AlignName);
            m_Master.MasterType = XmlHelperR.ReadAttributeInt(MasterConst.MasterType, m_Master.MasterType);
        }

        

	    #endregion

        #region Load

        public void LoadPageSheet()
        {
            new PageSheetMapperVsdx(m_diagram, m_Master.PageSheet, XmlHelperR).Load();
        }

        public void LoadIcon()
        {
            m_Master.Icon = XmlHelperR.ReadBase64Value();
        }

        public void LoadRelId()
        {
            m_Master.RelId = XmlHelperR.ReadAttribute(VsdxConst.RelId, string.Empty);
        }

        #endregion Load
    }
}
