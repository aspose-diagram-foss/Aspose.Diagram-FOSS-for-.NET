namespace Aspose.Diagram
{

    /// <summary>
    /// When it is contained in a Group element, the DisplayMode element specifies how a group shape and its members are displayed.
    /// When it is contained in a SmartTagDef element, the DisplayMode element determines whether the smart tag appears when the user pauses the mouse over the tag, when the shape is selected, or all the time.
    /// </summary>
    public enum DisplayModeValue
    {
        /// <summary>
        /// Hides the group shape and text.
        /// </summary>
        HidesShapeText,
        /// <summary>
        /// Displays the group shape behind member shapes.
        /// </summary>
        DisplaysShapeBehindMemberShapes,
        /// <summary>
        /// Displays the group shape in front of member shapes.
        /// </summary>
        DisplaysShapeFrontMemberShapes,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
