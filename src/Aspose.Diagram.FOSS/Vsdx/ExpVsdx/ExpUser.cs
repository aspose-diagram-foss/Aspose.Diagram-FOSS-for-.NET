namespace Aspose.Diagram.OpenXML
{
    class ExpUser
    {
        private User m_user;
        private User m_masteruser;
        private XmlTextWriter m_writer;
        internal ExpUser(User user, XmlTextWriter writer, User masteruser)
        {
            m_user = user;
            m_masteruser = masteruser;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            if (m_user.NameU.Length > 0)
            {
                m_writer.WriteAttributeString(VsdxConst.N, m_user.NameU);
            }

            if (m_user.Name.Length > 0)
            {
                m_writer.WriteAttributeString(VsdxConst.LocalName, m_user.Name);
            }

            m_writer.WriteBoolAttribute(DGConst.Del, m_user.Del);
            if (m_masteruser == null || !m_user.Value.Equals(m_masteruser.Value))
            {
                WriteValue();
            }
            if (m_masteruser == null || !m_user.Prompt.Equals(m_masteruser.Prompt))
            {
                WritePrompt();
            }
            m_writer.WriteEndElement();
        }
        internal void WriteValue()
        {
            m_writer.SaveValue(DGConst.UserConst.Value, m_user.Value);
        }

        internal void WritePrompt()
        {
            m_writer.SaveValue(DGConst.UserConst.Prompt, m_user.Prompt);
        }
    }
}
