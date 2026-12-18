namespace Aspose.Diagram
{
    /// <summary>
    /// Determines the case of a shape's text.
    /// All capital (uppercase) letters (1) and initial capital letters (2) do not change the appearance of text that was entered in all capital letters. The text must be entered in lowercase letters for these options to show an effect.
    /// </summary>
    public enum CaseValue
    {
        /// <summary>
        /// Normal case.
        /// </summary>
        NormalCase = 0,
        /// <summary>
        /// All capital (uppercase) letters.
        /// </summary>
        AllCapitalLetters = 1,
        /// <summary>
        /// Initial capital letters only.
        /// </summary>
        InitialCapitalLettersOnly,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault

    }
}
