namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Event class (vsdx).
	/// </summary>
    internal class EventMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Event m_Event;
		#endregion

		#region Public Constructors 
        public EventMapperVsdx(Event event_, VsdxXmlHelper xmlHelper)
            : base(event_.Node, xmlHelper)
		{
            m_Event = event_;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.EventConst.TheData:
                    LoadTheData();
                    break;
                case DGConst.EventConst.TheText:
                    LoadTheText();
                    break;
                case DGConst.EventConst.EventDblClick:
                    LoadEventDblClick();
                    break;
                case DGConst.EventConst.EventXFMod:
                    LoadEventXFMod();
                    break;
                case DGConst.EventConst.EventDrop:
                    LoadEventDrop();
                    break;
                case DGConst.EventConst.EventMultiDrop:
                    LoadEventMultiDrop();
                    break;

            }
        }
        

       

		#endregion

		#region Private methods

        #region Load
        public void LoadTheData()
        {
            LoadValue(m_Event.TheData);
        }
        public void LoadTheText()
        {
            LoadValue(m_Event.TheText);
        }
        public void LoadEventDblClick()
        {
            LoadValue(m_Event.EventDblClick);
        }
        public void LoadEventXFMod()
        {
            LoadValue(m_Event.EventXFMod);
        }
        public void LoadEventDrop()
        {
            LoadValue(m_Event.EventDrop);
        }
        public void LoadEventMultiDrop()
        {
            LoadValue(m_Event.EventMultiDrop);
        }
        #endregion

        

        #endregion



    }
}
