namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Connection class (Vsdx).
	/// </summary>
    internal class ConnectionsMapperVsdx : VsdxMapperSection
	{

		#region Private fields
        private ConnectionCollection m_Connections;
		private Connection m_Connection;
		#endregion

		#region Public Constructors 
        public ConnectionsMapperVsdx(Node parentNode,
            ConnectionCollection connections, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
			m_Connections = connections;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewConnection();
                        break;
                    case DGConst.ConnectionConst.X:
                        LoadX();
                        break;
                    case DGConst.ConnectionConst.Y:
                        LoadY();
                        break;
                    case DGConst.ConnectionConst.DirX:
                        LoadDirX();
                        break;
                    case DGConst.ConnectionConst.DirY:
                        LoadDirY();
                        break;
                    case DGConst.ConnectionConst.Type:
                        LoadType();
                        break;
                    case DGConst.ConnectionConst.AutoGen:
                        LoadAutoGen();
                        break;
                    case DGConst.ConnectionConst.Prompt:
                        LoadPrompt();
                        break;
                }

            }
        }
		

        

		#endregion

		#region Private methods

        #region Load

        public void NewConnection()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Connections.IsExist(ix))
                m_Connection = m_Connections[ix];
            else
            {
                m_Connection = new Connection(this.Node);
                m_Connection.IX = ix;
                m_Connections.Add(m_Connection);
            }
            m_Connection.Name = XmlHelperR.ReadAttribute(VsdxConst.N, m_Connection.Name);
            m_Connection.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_Connection.NameU);
        }

        public void LoadX()
		{
			LoadValue(m_Connection.X);
		}

		public void LoadY()
		{
			LoadValue(m_Connection.Y);
		}

		public void LoadDirX()
		{
			LoadValue(m_Connection.DirX);
		}

		public void LoadDirY()
		{
			LoadValue(m_Connection.DirY);
		}

		public void LoadType()
		{
			LoadValue(m_Connection.Type.Ufe);
			m_Connection.Type.Value =
                (TypeConnectionValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadAutoGen()
		{
			LoadValue(m_Connection.AutoGen);
		}

		public void LoadPrompt()
		{
			LoadValue(m_Connection.Prompt);
		}
		#endregion

        

        #endregion

    }
}
