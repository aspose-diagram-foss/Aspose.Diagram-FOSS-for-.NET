namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the type of shadow for a shape. 
    /// </summary>
    public enum ShapeShdwShowValue
    {
        /// <summary>
        /// Specifies that the shadow effect set is displayed only if the shape has a Geometry Section_Type.
        /// </summary>
        HasGeomShow,
        /// <summary>
        /// Specifies that the shadow effect set is displayed only if the shape has a Geometry Section_Type
        /// and the shape is a top-level shape.
        /// </summary>
        TopLevelShow,
        /// <summary>
        /// Specifies that the shadow effect set is always displayed.
        /// </summary>
        AlwaysShow,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
