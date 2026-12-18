namespace Aspose.Diagram
{
    /// <summary>
    ///  An enumerated value that may be one of the following: Drawing, Sheet, Stencil, or Icon. A Window element of WindowType='Stencil' must appear after its parent drawing window (WindowType='Drawing') and before any other drawing window elements.
    /// </summary>
    public enum WindowTypeValue
    {
        /// <summary>
        /// Drawing
        /// </summary>
        Drawing = 1,
        /// <summary>
        /// Stencil.
        /// </summary>
        Stencil = 2,
        /// <summary>
        /// Sheet
        /// </summary>
        Sheet = 3,
        /// <summary>
        /// Icon.
        /// </summary>
        Icon = 4,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
