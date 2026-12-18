namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies how a placeable shape flips and/or rotates on the page when a user selects Lay Out Shapes (Shapes menu).
    /// </summary>
    public enum ShapePlaceFlipValue
    {
        /// <summary>
        /// Use page default.
        /// </summary>
        UsePageDefault = 0,
        /// <summary>
        /// Flip horizontal.
        /// </summary>
        FlipHorizontal = 1,
        /// <summary>
        /// Flip vertical.
        /// </summary>
        FlipVertical = 2,
        /// <summary>
        /// Flip in 90 degree increments between 0 and 270.
        /// </summary>
        Flip90DegreeIncrementBetween0And270 = 4,
        /// <summary>
        /// No flip.
        /// </summary>
        NoFlip = 8,
        /// <summary>
        /// Undefined
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
