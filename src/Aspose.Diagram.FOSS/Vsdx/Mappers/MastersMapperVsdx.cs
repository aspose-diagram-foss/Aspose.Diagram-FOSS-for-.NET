namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Masters Collection class (Vsdx).
    /// </summary>
    internal class MastersMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public MastersMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Masters.Node, xmlHelper)
		{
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
                if (element.Value == MasterConst.Master)
                {
                    NewMaster();
                }   
            }
        }
       

	    #endregion

        #region Load

        public void NewMaster()
        {
            Master newMaster = new Master(Node);
            new MasterMapperVsdx(m_diagram, newMaster, XmlHelperR).Load();
            m_diagram.Masters.Add(newMaster);
        }

        #endregion Load
    }
}
