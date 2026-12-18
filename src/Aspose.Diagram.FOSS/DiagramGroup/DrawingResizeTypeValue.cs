namespace Aspose.Diagram
{

    /// <summary>
    /// Determines whether the drawing page resizes automatically to fit the diagram. 
    /// </summary>
    public enum DrawingResizeTypeValue
    {
        /// <summary>
        /// Whether the page resizes automatically depends on the value of the DrawingSizeType cell. If DrawingSizeType = 0 (the drawing page size is the same as the size of the printed page), the page resizes automatically. If the value of DrawingSizeType is anything other than zero (0), the page does not resize automatically.
        /// </summary>
        DependsOnDrawingSizeType,
        /// <summary>
        /// The drawing page resizes automatically.
        /// </summary>
        Automatically,
        /// <summary>
        /// The drawing page does not resize automatically.
        /// </summary>
        NotAutomatically,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
