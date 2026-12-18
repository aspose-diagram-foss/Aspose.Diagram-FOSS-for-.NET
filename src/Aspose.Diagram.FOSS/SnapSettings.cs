using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies the objects that shapes snap to when snap is active in the window. The value may be a sum of the values.
    /// </summary>
    [Flags]
    public enum SnapSettings
    {
        /// <summary>
        /// Snap to nothing.
        /// </summary>
        None = 0,
        /// <summary>
        /// Snap to ruler subdivisions.
        /// </summary>
        RulerSubdivisions = 1,
        /// <summary>
        /// Snap to grid.
        /// </summary>
        Grid = 2,
        /// <summary>
        /// Snap to guides.
        /// </summary>
        Guides = 4,
        /// <summary>
        /// Snap to selection handles.
        /// </summary>
        Handles = 8,
        /// <summary>
        /// Snap to vertices.
        /// </summary>
        Vertices = 16,
        /// <summary>
        /// Snap to connection points.
        /// </summary>
        ConnectionPoints = 32,
        /// <summary>
        /// Snap to the visible edges of shapes.
        /// </summary>
        Geometry = 256,
        /// <summary>
        /// Snap to alignment box.
        /// </summary>
        AlignmentBox = 512,
        /// <summary>
        /// Snap to shape extensions options.
        /// </summary>
        Extensions = 1024,
        /// <summary>
        /// Snap disabled.
        /// </summary>
        Disabled = 32768,
        /// <summary>
        /// Snap to intersections.
        /// </summary>
        Intersections = 65536,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
