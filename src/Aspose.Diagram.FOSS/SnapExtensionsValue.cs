namespace Aspose.Diagram
{


    /// <summary>
    /// Specifies whether a specific snap extension setting is enabled or disabled for the active window. The value can be a sum of the values in the following table.
    /// </summary>
    public enum SnapExtensionsValue
    {
        /// <summary>
        /// Snap to nothing.
        /// </summary>
        SnapToNothing = 0,
        /// <summary>
        /// Snap to alignment box extension.
        /// </summary>
        SnapToAlignmentBoxExtension = 1,
        /// <summary>
        /// Snap to center axis extension.
        /// </summary>
        SnapToCenterAxisExtension = 2,
        /// <summary>
        /// Snap to curve tangent extension.
        /// </summary>
        SnapToCurveTangentExtension = 4,
        /// <summary>
        /// Snap to end point extension.
        /// </summary>
        SnapToEndPointExtension = 8,
        /// <summary>
        /// Snap to mid point extension.
        /// </summary>
        SnapToMidPointExtension = 16,
        /// <summary>
        /// Snap to linear extension.
        /// </summary>
        SnapToLinearExtension = 32,
        /// <summary>
        /// Snap to curve extension.
        /// </summary>
        SnapToCurveExtension = 64,
        /// <summary>
        /// Snap to end point perpendicular extension.
        /// </summary>
        SnapToEndPointPerpendicularExtension = 128,
        /// <summary>
        /// Snap to mid point perpendicular extension.
        /// </summary>
        SnapToMidPointPerpendicularExtension = 256,
        /// <summary>
        /// Snap to end point horizontal extension.
        /// </summary>
        SnapToEndPointHorizontalExtension = 512,
        /// <summary>
        /// Snap to end point vertical extension.
        /// </summary>
        SnapToEndPointVerticalExtension = 1024,
        /// <summary>
        /// Snap to ellipse center extension.
        /// </summary>
        SnapToEllipseCenterExtension = 2048,
        /// <summary>
        /// Snap to isometric angles extension.
        /// </summary>
        SnapToIsometricAnglesExtension = 4096,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
