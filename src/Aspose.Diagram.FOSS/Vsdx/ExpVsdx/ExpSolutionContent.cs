namespace Aspose.Diagram.OpenXML
{
    class ExpSolutionContent
    {
        private Diagram m_diagram;
        private SolutionXML m_solution;
        private XmlTextWriter m_writer;
        internal ExpSolutionContent(Diagram diagram, SolutionXML solution, XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_solution = solution;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DGConst.SolutionXML);
            m_writer.WriteAttributeString(DGConst.Name,m_solution.Name);
            m_writer.WriteRaw(m_solution.XmlValue);
            m_writer.WriteEndElement();


        }
       

    }
}
