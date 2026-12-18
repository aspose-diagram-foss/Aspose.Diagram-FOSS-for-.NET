using System.IO;


namespace Aspose.Diagram
{
    /// <summary>
    /// Class contains common utilites for binary data reading.
    /// </summary>
    internal class BinUtils
    {
        #region Private constructor

        private BinUtils() { }

        #endregion

        #region Public static methods
        

        /// <summary>
        /// Reads 4 bytes integer from a binary data with offset.
        /// </summary>
        /// <param name="data">The binary data.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>The integer.</returns>
        public static int ReadInt(byte[] data, int offset)
        {
            return (int)ToValue(data, offset, 4);
        }

        /// <summary>
        /// Horner scheme - converts binary data to long value.
        /// </summary>
        /// <param name="data">The binary data.</param>
        /// <param name="offset">The offset.</param>
        /// <param name="len">The length of the value.</param>
        /// <returns>The ling value.</returns>
        public static long ToValue(byte[] data, int offset, int len)
        {
            long val = 0;
            for (int i = 0; i < len; i++)
            {
                val = val * 256 + data[offset + len - i - 1];
            }
            return val;
        }

        /// <summary>
        /// Reads signed short value from a binary data with offset.
        /// </summary>
        /// <param name="data">The binary data.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>The unsigned short value.</returns>
        public static short ReadShort(byte[] data, int offset)
        {
            if (data != null)
            {
                using (MemoryStream ms = new MemoryStream(data, offset, 2, true))
                {
                    BinaryReader br = new BinaryReader(ms);
                    return br.ReadInt16();
                }
            }
            return 0;
        }
        
        #endregion
    }
}
