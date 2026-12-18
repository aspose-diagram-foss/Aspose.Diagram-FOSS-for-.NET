using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the objects that shapes glue to when glue is enabled in the document.
    /// </summary>
    [Flags]
    public enum GlueSettingsValue
    {
        /// <summary>
        /// Glue is enabled, but no other glue settings are enabled.
        /// </summary>
        GlueIsEnabled = 0,
        /// <summary>
        /// Glue to guides.
        /// </summary>
        GlueToGuides = 1,
        /// <summary>
        /// Glue to handles.
        /// </summary>
        GlueToHandles = 2,
        /// <summary>
        /// Glue to vertices.
        /// </summary>
        GlueToVertices = 4,
        /// <summary>
        /// Glue to connection points.
        /// </summary>
        GlueToConnectionPoints = 8,
        /// <summary>
        /// Glue to geometry.
        /// </summary>
        GlueToGeometry = 32,
        /// <summary>
        /// Glue is disabled.
        /// </summary>
        GlueIsDisabled = 32768,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
