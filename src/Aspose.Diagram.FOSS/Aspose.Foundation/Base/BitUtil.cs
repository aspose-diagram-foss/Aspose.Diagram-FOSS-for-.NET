namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Bit utility functions.
    /// Functions that operate on bits within values of integral types.
    /// </summary>
    internal class BitUtil
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private BitUtil()
        {
        }

        
        /// <summary>
        /// Changes byte order.
        /// </summary>
        [System.CLSCompliantAttribute(false)]
        public static ushort SwapUInt16(ushort value)
        {
            //Since the value is unsigned, it is safe to shift right.
            return (ushort)(((value & 0x00FF) << 8) | ((value & 0xFF00) >> 8));
        }

    }
}
