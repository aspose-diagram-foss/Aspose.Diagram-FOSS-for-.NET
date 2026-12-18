namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies whether objects are placeable or routable in diagrams when you use Microsoft Visio to lay out shapes on the drawing page.
    /// </summary>
    public enum ObjTypeValue
    {
        /// <summary>
        /// Visio decides based on the drawing context.
        /// </summary>
        DrawingContext = 0,
        /// <summary>
        /// Shape is placeable.
        /// </summary>
        ShapePlaceable = 1,
        /// <summary>
        /// Shape is routable.
        /// </summary>
        ShapeRoutable = 2,
        /// <summary>
        /// Shape is not placeable, not routable.
        /// </summary>
        ShapeNotPlaceableNotRoutable = 4,
        /// <summary>
        /// Group contains placeable/routable shapes.
        /// </summary>
        ShapePlaceableRoutable = 8,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
