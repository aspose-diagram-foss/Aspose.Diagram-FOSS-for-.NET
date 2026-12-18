namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Connect class (Vsdx).
	/// </summary>
    internal class ConnectMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Connect m_Connect;
		#endregion

		#region Public Constructors 
        public ConnectMapperVsdx(Connect connect, VsdxXmlHelper xmlHelper)
            : base(connect.Node, xmlHelper)
		{
            m_Connect = connect;
		}
		#endregion

		#region Protected methods

        protected override void ReadAttributes()
        {
            m_Connect.FromSheet = XmlHelperR.ReadAttributeLong(ConnectConst.FromSheet, m_Connect.FromSheet);
            m_Connect.FromCell = XmlHelperR.ReadAttribute(ConnectConst.FromCell, m_Connect.FromCell);
            m_Connect.FromPart = (FromPartValue)XmlHelperR.ReadAttributeInt(ConnectConst.FromPart, (int)m_Connect.FromPart);
            m_Connect.ToSheet = XmlHelperR.ReadAttributeLong(ConnectConst.ToSheet, m_Connect.ToSheet);
            m_Connect.ToCell = XmlHelperR.ReadAttribute(ConnectConst.ToCell, m_Connect.ToCell);
            m_Connect.ToPart = (ToPartValue)XmlHelperR.ReadAttributeInt(ConnectConst.ToPart, (int)m_Connect.ToPart);
        }

        protected override void ReadChildElements()
        {
            //no child elements
        }

	    #endregion
	}
}
