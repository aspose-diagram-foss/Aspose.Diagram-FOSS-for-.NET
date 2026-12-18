namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Help class (XML).
	/// </summary>
    internal class HelpMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Help m_Help;
		#endregion

		#region Public Constructors 
        public HelpMapperVsdx(Help help, VsdxXmlHelper xmlHelper)
            : base(help.Node, xmlHelper)
		{
            m_Help = help;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.HelpConst.HelpTopic:
                    LoadHelpTopic();
                    break;
                case DGConst.HelpConst.Copyright:
                    LoadCopyright();
                    break;
              
            }
        }
        
       

		#endregion

		#region Private methods

        public void LoadHelpTopic()
        {
            LoadValue(m_Help.HelpTopic);
        }

        public void LoadCopyright()
        {
            LoadValue(m_Help.Copyright);
        }

        

		#endregion




	}
}
