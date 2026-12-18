namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies constants that identify which shapes to return, based on the dimensionality and directionality of the connection points that are glued to a particular shape; passed to the Shape.GluedShapes method.
    /// </summary>
    public enum GluedShapesFlags
    {
        /// <summary>
        /// Return IDs of all 1-D shapes that are glued to this shape.
        /// </summary>
        GluedShapesAll1D,
        /// <summary>
        /// Return IDs of 1-D shapes whose end points are glued to this shape.
        /// </summary>
        GluedShapesIncoming1D,
        /// <summary>
        /// Return IDs of 1-D shapes whose begin points are glued to this shape.
        /// </summary>
        GluedShapesOutgoing1D,
        /// <summary>
        /// Return all 2-D shapes that are glued to this shape and all 2-D shapes to which this shape is glued. 
        /// </summary>
        GluedShapesAll2D,
        /// <summary>
        /// If the source object is a 1-D shape, return IDs of 2-D shape to which the begin point is glued. 
        /// If the source object is a 2-D shape, return IDs of 2-D shapes that are glued to this shape.
        /// </summary>
        GluedShapesIncoming2D,
        /// <summary>
        /// If the source object is a 1-D shape, return IDs of 2-D shape to which the end point is glued. 
        /// If the source object is a 2-D shape, return IDs of 2-D shapes to which this shape is glued.
        /// </summary>
        GluedShapesOutgoing2D
    }
}
