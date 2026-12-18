namespace Aspose.Diagram.OpenXML
{
    class ExpGroup
    {
        private Group m_group;
        private XmlTextWriter m_writer;
        internal ExpGroup(Group group, XmlTextWriter writer)
        {
            m_group = group;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteSelectMode();
            WriteDisplayMode();
            WriteIsDropTarget();
            WriteIsSnapTarget();
            WriteIsTextEditTarget();
            WriteDontMoveChildren();
        }


        #region WriteGroup
        internal void WriteSelectMode()
        {
            m_writer.SaveValue(DGConst.GroupConst.SelectMode, m_group.SelectMode.Ufe,(int)m_group.SelectMode.Value);
        }
        internal void WriteDisplayMode()
        {
            m_writer.SaveValue(DGConst.GroupConst.DisplayMode, m_group.DisplayMode.Ufe, (int)m_group.DisplayMode.Value);
        }
        internal void WriteIsDropTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsDropTarget, m_group.IsDropTarget);
        }
        internal void WriteIsSnapTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsSnapTarget, m_group.IsSnapTarget);
        }
        internal void WriteIsTextEditTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsTextEditTarget, m_group.IsTextEditTarget);
        }
        internal void WriteDontMoveChildren()
        {
            m_writer.SaveValue(DGConst.GroupConst.DontMoveChildren, m_group.DontMoveChildren);
        }
        #endregion
    }
}
