namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EventItem class (Vsdx).
    /// </summary>
    internal class EventItemMapperVsdx : VsdxMapper
    {

        #region Private fields
        private EventItem m_EventItem;
        #endregion

    	#region Public Constructors 
        public EventItemMapperVsdx(EventItem eventItem, VsdxXmlHelper xmlHelper)
            : base(eventItem.Node, xmlHelper)
		{
            m_EventItem = eventItem;
		}
		#endregion

		#region Protected methods

        protected override void ReadAttributes()
        {
            m_EventItem.ID = XmlHelperR.ReadAttributeInt(EventItemConst.ID, m_EventItem.ID);
            m_EventItem.Action = XmlHelperR.ReadAttributeInt(EventItemConst.Action, m_EventItem.Action);
            m_EventItem.EventCode = XmlHelperR.ReadAttributeInt(EventItemConst.EventCode, m_EventItem.EventCode);
            m_EventItem.Target = XmlHelperR.ReadAttribute(EventItemConst.Target, m_EventItem.Target);
            m_EventItem.TargetArgs = XmlHelperR.ReadAttribute(EventItemConst.TargetArgs, m_EventItem.TargetArgs);
            m_EventItem.Enabled = XmlHelperR.ReadAttributeBool(EventItemConst.Enabled, m_EventItem.Enabled);
        }

        #endregion
    }
}
