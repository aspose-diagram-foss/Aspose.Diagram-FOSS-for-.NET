namespace Aspose.Diagram.OpenXML
{
    class ExpSolutions
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpSolutions(Diagram diagram, XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement(DGConst.Solutions);
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            WriteSolutions();
            m_writer.WriteEndElement();

        }
        private void WriteSolutions()
        {
            for (int i = 0; i < m_diagram.SolutionXMLs.Count; i++)
            {
                SolutionXML solution = m_diagram.SolutionXMLs[i];
                WriteSolution(solution,i);
            }
        }
        private void WriteSolution(SolutionXML solution,int num)
        {
            m_writer.WriteStartElement(DGConst.Solution);
            SaveAttributes(solution);
            WriteRel(solution,num);
            m_writer.WriteEndElement();
        }

        private void SaveAttributes(SolutionXML solution)
        {
            m_writer.WriteAttributeString(DGConst.Name, solution.Name);
      
        }

        private void WriteRel(SolutionXML solution,int num)
        {
            m_writer.WriteStartElement(VsdxConst.Rel);
            if (solution.RelId == null)
            {
                solution.RelId = "rId" +( num+1);
            }
            m_writer.WriteAttributeString(VsdxConst.RelId, solution.RelId);
            m_writer.WriteEndElement();
        }
    }
}
