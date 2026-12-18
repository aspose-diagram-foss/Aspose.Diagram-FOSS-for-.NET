namespace Aspose.Diagram.OpenXML
{
    class ExpHelp
    {
        private Help m_help;
        private XmlTextWriter m_writer;
        internal ExpHelp(Help help, XmlTextWriter writer)
        {
            m_help = help;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteHelpTopic();
            WriteCopyright();
        }


        #region WriteHelp
        internal void WriteHelpTopic()
        {
            m_writer.SaveValue(DGConst.HelpConst.HelpTopic, m_help.HelpTopic);
        }

        internal void WriteCopyright()
        {
            m_writer.SaveValue(DGConst.HelpConst.Copyright, m_help.Copyright);
        }

        #endregion
    }
}
