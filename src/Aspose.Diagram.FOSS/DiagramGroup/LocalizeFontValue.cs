namespace Aspose.Diagram
{

    /// <summary>
    ///Specifies whether the shape text should be localized (translated into another language).
    /// </summary>
    public enum LocalizeFontValue
    {
        /// <summary>
        /// Localize the font only if it is Arial or Symbol (the default).
        /// </summary>
        LocalizeFontOnlyArialSymbol,
        /// <summary>
        /// Always localize the font.
        /// </summary>
        AlwaysLocalizeFont,
        /// <summary>
        /// Never localize the font. 
        /// </summary>
        NeverLocalizeFont,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
