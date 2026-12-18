namespace Aspose.Diagram
{
    /// <summary>
    ///Type specifies a data type for the text field value.
    /// </summary>
    public enum TypeFieldValue
    {
        /// <summary>
        /// String.
        /// </summary>
        String = 0,
        /// <summary>
        /// Number. Includes date, time, duration, and currency values as well as scalars, dimensions, and angles.
        /// </summary>
        Number = 2,
        /// <summary>
        /// Date or time value. Displays days, months, and years, or seconds, minutes, and hours, or a combined date and time value.
        /// </summary>
        DateTime = 5,
        /// <summary>
        /// Duration value. Displays elapsed time.
        /// </summary>
        Duration = 6,
        /// <summary>
        /// Currency value. Uses the system's current regional settings.
        /// </summary>
        Currency = 7,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
