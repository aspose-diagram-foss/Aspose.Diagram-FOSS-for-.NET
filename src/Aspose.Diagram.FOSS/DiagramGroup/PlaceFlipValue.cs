namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies how placeable shapes flip and/or rotate on a page when shapes are laid out using the Lay Out Shapes command in Microsoft Visio. The following hexadecimal values are allowed.
    /// </summary>
    public enum PlaceFlipValue
    {
        /// <summary>
        /// Default. Do not flip.
        /// </summary>
        DefaultNoFlip,
        /// <summary>
        /// Flip horizontal.
        /// </summary>
        FlipHorizontal,
        /// <summary>
        /// Flip vertical.
        /// </summary>
        FlipVertical,
        /// <summary>
        /// Flip in 90-degree increments.
        /// </summary>
        Flip90Increments,
        /// <summary>
        /// No flip.
        /// </summary>
        NoFlip,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
