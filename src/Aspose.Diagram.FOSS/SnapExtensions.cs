using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies whether a specific snap extension setting is enabled or disabled for the active window. The value can be a sum of the values.
    /// </summary>
    [Flags]
    public enum SnapExtensions
    {
        /// <summary>
        /// Snap to nothing.
        /// </summary>
        None = 0,
        /// <summary>
        /// Snap to alignment box extension.
        /// </summary>
        AlignmentBoxExtension = 1,
        /// <summary>
        /// Snap to center axis extension.
        /// </summary>
        CenterAxes = 2,
        /// <summary>
        /// Snap to curve tangent extension.
        /// </summary>
        CurveTangent = 4,
        /// <summary>
        /// Snap to end point extension.
        /// </summary>
        Endpoint = 8,
        /// <summary>
        /// Snap to mid point extension.
        /// </summary>
        Midpoint = 16,
        /// <summary>
        /// Snap to linear extension.
        /// </summary>
        LinearExtension = 32,
        /// <summary>
        /// Snap to curve extension.
        /// </summary>
        CurveExtension = 64,
        /// <summary>
        /// Snap to end point perpendicular extension.
        /// </summary>
        EndpointPerpendicular = 128,
        /// <summary>
        /// Snap to mid point perpendicular extension.
        /// </summary>
        MidpointPerpendicular = 256,
        /// <summary>
        /// Snap to end point horizontal extension.
        /// </summary>
        EndpointHorizontal = 512,
        /// <summary>
        /// Snap to end point vertical extension.
        /// </summary>
        EndpointVertical = 1024,
        /// <summary>
        /// Snap to ellipse center extension.
        /// </summary>
        EllipseCenter = 2048,
        /// <summary>
        /// Snap to isometric angles extension.
        /// </summary>
        IsometricAngles = 4096,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
