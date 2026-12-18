namespace Aspose.Diagram
{
    /// <summary>
    /// Represents style of drawing lines.
    /// </summary>
    public enum CompoundTypeValue
    {
        /// <summary>
        /// Single line (of width lineWidth)
        /// </summary>
        Single,

        /// <summary>
        /// Three lines, thin, thick, thin
        /// </summary>
        ThickBetweenThin,

        /// <summary>
        /// Double lines, one thin, one thick
        /// </summary>
        ThinThick,

        /// <summary>
        /// Double lines, one thick, one thin
        /// </summary>
        ThickThin,

        /// <summary>
        /// Double lines of equal width
        /// </summary>
        ThinThin,

        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault

    }
}
