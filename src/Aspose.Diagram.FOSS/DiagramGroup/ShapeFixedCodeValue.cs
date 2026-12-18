namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies placement behavior for a placeable shape.
    /// </summary>
    public enum ShapeFixedCodeValue
    {
        /// <summary>
        /// Don't move this shape when using the Lay Out Shapes command in Microsoft Visio.
        /// </summary>
        NoMoveUsingLayOutShapes = 1,
        /// <summary>
        /// Don't move this shape and do not allow other placeable shapes to be placed on it.
        /// </summary>
        NoMoveAndNoAllowShapesPlaced = 2,
        /// <summary>
        /// Don't move this shape but do allow other placeable shapes to be placed on it.
        /// </summary>
        NoMoveAllowShapesPlaced = 4,
        /// <summary>
        /// Ignore connection point locations when being routed to.
        /// </summary>
        IgnoreConnectionPoint = 32,
        /// <summary>
        /// Only allow routing to sides with connection points.
        /// </summary>
        AllowRoutingToSidesWithConnectionPoints = 64,
        /// <summary>
        /// Don't glue to the perimeter of this shape. Glue to the shape's alignment box instead.
        /// </summary>
        NoGlueToPerimeter = 128,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
