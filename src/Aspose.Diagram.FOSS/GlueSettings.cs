using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// The bit values indicate that a specific glue setting is on or off. The value may be a sum of the values:
    /// </summary>
    [Flags]
    public enum GlueSettings
    {
        /// <summary>
        /// Glue is enabled, but no other glue settings are enabled.
        /// </summary>
        None = 0,
        /// <summary>
        ///  Glue to guides.
        /// </summary>
        Guides = 1,
        /// <summary>
        /// Glue to handles.
        /// </summary>
        Handles = 2,
        /// <summary>
        /// Glue to vertices.
        /// </summary>
        Vertices = 4,
        /// <summary>
        /// Glue to connection points.
        /// </summary>
        ConnectionPoints = 8,
        /// <summary>
        /// Glue to geometry.
        /// </summary>
        Geometry = 32,
        /// <summary>
        /// Glue is disabled
        /// </summary>
        Disabled = 32768,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
