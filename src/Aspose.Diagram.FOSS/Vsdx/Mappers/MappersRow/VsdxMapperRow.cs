using System;

namespace Aspose.Diagram
{
    internal class VsdxMapperRow : VsdxMapper
    {
        public VsdxMapperRow(Node node, VsdxXmlHelper vsdxXmlHelper)
            :base(node,vsdxXmlHelper)
		{
        }

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Row))
            {
                try
                {
                }
                catch (Exception exc)//unknown exception
                {
                    Except.DiagramException(Resource.GetString("elemerr2", element.Value, Node.Path) + ShareConst.Prob + exc.Message);
                }
            }
        }
    }
}
