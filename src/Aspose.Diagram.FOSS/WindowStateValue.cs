using System;

namespace Aspose.Diagram
{

    /// <summary>
    /// An integer specifying bit flags. This attribute can be a sum of the following values.
    /// </summary>
    [Flags]
    public enum WindowStateValue
    {
        /// <summary>
        /// Restored.
        /// </summary>
        Restored = 268435456,
        /// <summary>
        /// Maximized.
        /// </summary>
        Maximized = 1073741824,
        /// <summary>
        /// Minimized.
        /// </summary>
        Minimized = 536870912,
        /// <summary>
        /// Docked left.
        /// </summary>
        DockedLeft = 1,
        /// <summary>
        /// Docked top.
        /// </summary>
        DockedTop = 2,
        /// <summary>
        /// Docked right.
        /// </summary>
        DockedRight = 4,
        /// <summary>
        /// Docked bottom.
        /// </summary>
        DockedBottom = 8,
        /// <summary>
        /// Doubleing.
        /// </summary>
        Doubleing = 16,
        /// <summary>
        /// Anchor left.
        /// </summary>
        AnchorLeft = 32,
        /// <summary>
        /// Anchor top.
        /// </summary>
        AnchorTop = 64,
        /// <summary>
        /// Anchor right.
        /// </summary>
        AnchorRight = 128,
        /// <summary>
        /// Anchor bottom.
        /// </summary>
        AnchorBottom = 256,
        /// <summary>
        /// Anchor merged.
        /// </summary>
        AnchorMerged = 1024,
        /// <summary>
        /// Active.
        /// </summary>
        Active = 67108864,
        /// <summary>
        /// Undefined.
        /// </summary>
        Undefined = ShareConst.IntDefault
    }
}
