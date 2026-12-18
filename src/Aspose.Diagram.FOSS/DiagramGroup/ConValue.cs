namespace Aspose.Diagram
{
    /// <summary>
    ///Specifies the type of behavior the x or y-coordinate of the control handle exhibits after the handle is moved.
    /// </summary>
    public enum ConValue
    {
        /// <summary>
        /// Proportional. The control handle can be moved, and it also moves in proportion with the shape when it is stretched.
        /// </summary>
        Proportional,
        /// <summary>
        /// Proportional locked. The control handle moves in proportion with the shape, but the control handle itself cannot be moved.
        /// </summary>
        ProportionalLocked,
        /// <summary>
        /// Offset from left edge. The control handle is offset a constant distance from the left side of the shape.
        /// </summary>
        OffsetFromLeftEdge,
        /// <summary>
        /// Offset from center. The control handle is offset a constant distance from the center of the shape.
        /// </summary>
        OffsetFromCenter,
        /// <summary>
        /// Offset from right edge. The control handle is offset a constant distance from the right side of the shape.
        /// </summary>
        OffsetFromRightEdge,
        /// <summary>
        /// Proportional, hidden.Same as 0, but the control handle is not visible.
        /// </summary>
        ProportionalHidden,
        /// <summary>
        /// Proportional locked, hidden. Same as 1, but the control handle is not visible.
        /// </summary>
        ProportionalLockedHidden,
        /// <summary>
        /// Offset from left edge, hidden. Same as 2, but the control handle is not visible.
        /// </summary>
        OffsetFromLeftEdgeHidden,
        /// <summary>
        /// Offset from center, hidden. Same as 3, but the control handle is not visible.
        /// </summary>
        OffsetFromCenterHidden,
        /// <summary>
        /// Offset from right edge, hidden. Same as 4, but the control handle is not visible.
        /// </summary>
        OffsetFromRightEdgeHidden,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
