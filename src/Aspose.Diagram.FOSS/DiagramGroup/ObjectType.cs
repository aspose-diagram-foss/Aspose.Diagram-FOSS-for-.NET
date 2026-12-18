using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// If the ForeignType attribute is "Object", the ForeignData element must also have an ObjectType attribute.
    /// </summary>
    [Flags]
    public enum ObjectType
    {
        /// <summary>
        /// Linked object.
        /// </summary>
        LinkedObject = 256,
        /// <summary>
        /// Embedded object.
        /// </summary>
        EmbeddedObject = 512,
        /// <summary>
        /// Control.
        /// </summary>
        Control = 1024,
        /// <summary>
        /// OLE2 named.
        /// </summary>
        OLE2Named = 16384,
        /// <summary>
        /// OLE2 object.
        /// </summary>
        OLE2Object = 32768,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
