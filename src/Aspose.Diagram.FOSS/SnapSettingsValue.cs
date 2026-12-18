using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies the objects that shapes snap to when snap is active in the window
    /// </summary>
    [Flags]
    public enum SnapSettingsValue
    {
        /// <summary>
        /// Snap to nothing.
        /// </summary>
        SnapToNothing = 0,
        /// <summary>
        /// Snap to ruler subdivisions.
        /// </summary>
        SnapToRulerSubdivisions = 1,
        /// <summary>
        /// Snap to grid.
        /// </summary>
        SnapToGrid = 2,
        /// <summary>
        /// Snap to guides.
        /// </summary>
        SnapToGuides = 4,
        /// <summary>
        /// Snap to selection handles.
        /// </summary>
        SnapToSelectionHandles = 8,
        /// <summary>
        /// Snap to vertices.
        /// </summary>
        SnapToVertices = 16,
        /// <summary>
        /// Snap to connection points.
        /// </summary>
        SnapToConnectionPoints = 32,
        /// <summary>
        /// Snap to the visible edges of shapes.
        /// </summary>
        SnapToTheVisibleEdgesOfShapes = 256,
        /// <summary>
        /// Snap to alignment box.
        /// </summary>
        SnapToAlignmentBox = 512,
        /// <summary>
        /// Snap to shape extensions options.
        /// </summary>
        SnapToShapeExtensionsOptions = 1024,
        /// <summary>
        /// Snap disabled.
        /// </summary>
        SnapDisabled = 32768,
        /// <summary>
        /// Snap to intersections.
        /// </summary>
        SnapToIntersections = 65536,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }

}
