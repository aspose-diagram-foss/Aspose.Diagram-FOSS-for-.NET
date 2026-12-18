namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Group class (Vsdx).
	/// </summary>
    internal class GroupMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Group m_Group;
		#endregion

		#region Public Constructors 
        public GroupMapperVsdx(Group group, VsdxXmlHelper xmlHelper)
            : base(group.Node, xmlHelper)
		{
            m_Group = group;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.GroupConst.SelectMode:
                    LoadSelectMode();
                    break;
                case DGConst.GroupConst.DisplayMode:
                    LoadDisplayMode();
                    break;
                case DGConst.GroupConst.IsDropTarget:
                    LoadIsDropTarget();
                    break;
                case DGConst.GroupConst.IsSnapTarget:
                    LoadIsSnapTarget();
                    break;
                case DGConst.GroupConst.IsTextEditTarget:
                    LoadIsTextEditTarget();
                    break;
                case DGConst.GroupConst.DontMoveChildren:
                    LoadDontMoveChildren();
                    break;

            }
        }
        

        
		#endregion

		#region Private methods
        #region Load
        public void LoadSelectMode()
        {
            LoadValue(m_Group.SelectMode.Ufe);
            m_Group.SelectMode.Value =
                (SelectModeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadDisplayMode()
        {
            LoadValue(m_Group.DisplayMode.Ufe);
            m_Group.DisplayMode.Value =
                (DisplayModeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadIsDropTarget()
        {
            LoadValue(m_Group.IsDropTarget);
        }

        public void LoadIsSnapTarget()
        {
            LoadValue(m_Group.IsSnapTarget);
        }

        public void LoadIsTextEditTarget()
        {
            LoadValue(m_Group.IsTextEditTarget);
        }

        public void LoadDontMoveChildren()
        {
            LoadValue(m_Group.DontMoveChildren);
        }


        #endregion


        

        #endregion




    }
}
