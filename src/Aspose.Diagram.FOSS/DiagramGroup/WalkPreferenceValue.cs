namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies whether an endpoint of a 1-D shape moves to a horizontal or vertical connection point on the shape it is glued to, using dynamic glue, when the shape is moved to an ambiguous position.
    /// </summary>
    public enum WalkPreferenceValue
    {
        /// <summary>
        /// The default. Both endpoints of the 1-D shape move to horizontal connection points (side-to-side connections).
        /// </summary>
        SideToSideConnections,
        /// <summary>
        /// The begin point of the 1-D shape moves to a vertical connection point, and the end point moves to a horizontal connection point (top-to-side or bottom-to-side connections).
        /// </summary>
        TopToSideOrBottomToSideConnections,
        /// <summary>
        /// The begin point of the 1-D shape moves to a horizontal connection point, and the end point moves to a vertical connection point (side-to-top or side-to-bottom connections).
        /// </summary>
        SideToTopOrSideToBottomConnections,
        /// <summary>
        /// Both endpoints of the 1-D shape move to vertical connection points (top-to-bottom connections).
        /// </summary>
        TopToBottomConnections,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
