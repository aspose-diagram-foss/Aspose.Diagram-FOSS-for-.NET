namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the type of visual feedback provided to users when they drag a connector.
    /// When the mouse button is released, the resulting connector shape is not affected by this setting. This element does not apply to routable connectors.
    /// </summary>
    public enum DynFeedbackValue
    {
        /// <summary>
        /// Remain straight (no legs).
        /// </summary>
        RemainStraight,
        /// <summary>
        /// Show three legs when dragged.
        /// </summary>
        ShowThreeLegs,
        /// <summary>
        /// Show five legs when dragged.
        /// </summary>
        ShowFiveLegs,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
