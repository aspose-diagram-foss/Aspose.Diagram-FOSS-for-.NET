namespace Aspose.Diagram
{

    /// <summary>
    /// Determines the dynamic connectors to which you want to add jumps.
    /// </summary>
    public enum LineJumpCodeValue
    {
        /// <summary>
        /// None.
        /// </summary>
        None,
        /// <summary>
        /// Horizontal lines.
        /// </summary>
        HorizontalLines,
        /// <summary>
        /// Vertical lines.
        /// </summary>
        VerticalLines,
        /// <summary>
        /// Last routed line.
        /// </summary>
        LastRoutedLine,
        /// <summary>
        /// Last displayed line (top shape in the display order).
        /// </summary>
        LastDisplayedLine,
        /// <summary>
        /// First displayed line (bottom shape in the display order).
        /// </summary>
        FirstDisplayedLine,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
