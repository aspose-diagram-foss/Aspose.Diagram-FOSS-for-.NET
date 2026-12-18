namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for User class (Vsdx).
	/// </summary>
	internal class UsersMapperVsdx : VsdxMapperSection
	{

		#region Private fields
		private User m_User;
        private UserCollection m_Users;
		#endregion

		#region Public Constructors 
        public UsersMapperVsdx(Node parentNode,
            UserCollection users, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
			m_Users = users;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))//some element exist 
            {
                if (element.Value == VsdxConst.Row)
                {
                    NewUser();
                }
                else if (element.Value == DGConst.UserConst.Value)
                {
                    LoadValue();
                }
                else if (element.Value == DGConst.UserConst.Prompt)
                {
                    LoadPrompt();
                }
            }
        }
		

       

		#endregion

		#region Private methods

        public void NewUser()
        {
            
            m_User = new User(this.Node);
            m_User.Name = XmlHelperR.ReadAttribute(VsdxConst.LocalName, m_User.Name);
            m_User.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_User.Del);
            m_User.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_User.NameU);
            m_User.ID = m_Users.Add(m_User)+1;

            if (m_User.NameU.Length > 0 && (m_User.Name == null || m_User.Name.Length == 0))
            {
                m_User.Name = m_User.NameU;
            }
        }

        public void LoadValue()
        {
            LoadValue(m_User.Value.Ufev);
            m_User.Value.Val = XmlHelperR.ReadAttribute(VsdxConst.V, m_User.Value.Val);
        }

        public void LoadPrompt()
		{
			LoadValue(m_User.Prompt);
		}

        

		#endregion

	}
}
