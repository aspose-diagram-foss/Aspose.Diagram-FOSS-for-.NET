namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies whether dynamic (shape-to-shape) glue is allowed when connecting to a shape.
    /// </summary>
    public enum GlueTypeValue
    {
        /// <summary>
        /// Default. Allow dynamic glue for the dynamic connector only; otherwise, use static glue.
        /// </summary>
        AllowDynamicGlueForDynamicConnector = 0,
        /// <summary>
        /// Allow dynamic glue (obsolete in Microsoft Visio 2002).
        /// </summary>
        AllowDynamicGlue2002 = 1,
        /// <summary>
        /// Allow dynamic glue.
        /// </summary>
        AllowDynamicGlue = 2,
        /// <summary>
        /// Do not allow dynamic glue.
        /// </summary>
        NoAllowDynamicGlue = 4,
        /// <summary>
        /// Do not allow this 2-D shape to be connected to using dynamic glue.
        /// </summary>
        NoAllow2DShape = 8,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
