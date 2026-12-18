namespace Aspose.Diagram
{
    /// <summary>
    ///Type specifies a data type for the custom property value.
    /// </summary>
    public enum TypePropValue
    {
        /// <summary>
        /// String. This is the default.
        /// </summary>
        String,
        /// <summary>
        /// Fixed list. Displays the list items in a drop-down combo box in the Custom Properties dialog box.
        /// </summary>
        FixedList,
        /// <summary>
        /// Number. Includes date, time, duration, and currency values as well as scalars, dimensions, and angles.
        /// </summary>
        Number,
        /// <summary>
        /// Boolean. Displays FALSE and TRUE as items users can select from a drop-down list box in the Custom Properties dialog box in the Visio application.
        /// </summary>
        Boolean,
        /// <summary>
        /// Variable list. Displays the list items in a drop-down combo box in the Custom Properties dialog box in Visio. Users can select a list item or enter a new item that is added to the current list in the Format element.
        /// </summary>
        VariableList,
        /// <summary>
        /// Date or time value. Displays days, months, and years, or seconds, minutes, and hours, or a combined date and time value.
        /// </summary>
        DateTime,
        /// <summary>
        /// Duration value. Displays elapsed time.
        /// </summary>
        Duration,
        /// <summary>
        /// Currency value. Uses the system's current Regional Settings.
        /// </summary>
        Currency,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
