using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Shapes Collection class (Vsdx).
    /// </summary>
    internal class ShapesMapperVsdx : VsdxMapper
    {
        #region Private fields
        private ShapeCollection m_shapes;
        private Diagram m_diagram;
        private Shape m_ParentShape;
        private int index = 0;
		#endregion

		#region Public Constructors 
        public ShapesMapperVsdx(Shape parentShape,Diagram diagram,ShapeCollection shapes, VsdxXmlHelper xmlHelper)
            : base(shapes.Node, xmlHelper)
		{
            m_ParentShape = parentShape;
            m_shapes = shapes;
            m_diagram = diagram;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
 
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == ShapeConst.Shape)
                {
                    NewShape();
                }
           }

        }

        
	    #endregion

        #region Load

        public void NewShape()
        {

                Shape newShape = new Shape(Node);
                new ShapeMapperVsdx(m_ParentShape, index, m_diagram, newShape, XmlHelperR).Load();

                m_shapes.Add(newShape);

                if (newShape != null && newShape.Layout != null)
                {
                    newShape.Layout.Relationships.Ufe.F = ShapeManipulationHelper.ReplaceSheetIDWithName(newShape, newShape.Layout.Relationships.Ufe.F);
                }
                 Aspose.Diagram.Manipulation.ShapeManipulationHelper.CombineMasterAndParentShapeName(newShape); //java51015

                index++;

        }

        #endregion Load
    }
}
