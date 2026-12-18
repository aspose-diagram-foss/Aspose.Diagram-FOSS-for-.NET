using System;

namespace Aspose.Diagram
{
    /// <summary>
    ///Specifies the character formatting applied to a range of text in the shape's text block.
    /// </summary>
    [FlagsAttribute]
    public enum StyleValue
    {
        /// <summary>
        /// Bold.
        /// </summary>
        Bold = 17,
        /// <summary>
        /// Italic.
        /// </summary>
        Italic = 34,
        /// <summary>
        /// Underline.
        /// </summary>
        Underline = 4,
        /// <summary>
        /// Small caps.
        /// </summary>
        SmallCaps = 8,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
