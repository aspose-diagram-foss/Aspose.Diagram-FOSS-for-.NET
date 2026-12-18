using System.Collections;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Array related utility functions.
    /// </summary>
    [System.Diagnostics.DebuggerStepThroughAttribute]
    internal class ArrayUtil
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private ArrayUtil() { }

        /// <summary>
        /// This code was copied and modified from Rotor.
        /// Performs a binary search without boxing elements of the array.
        /// </summary>
        /// <param name="array">Array to search in</param>
        /// <param name="index">Start index</param>
        /// <param name="length">Length of search area</param>
        /// <param name="value">Value to search for</param>
        /// <returns>Index of the found value or negated index of possible insertion</returns>
        public static int BinarySearch(int[] array, int index, int length, int value)
        {
            ////Debug.Assert(array != null);
            ////Debug.Assert((index >= 0) && (length >= 0));
            ////Debug.Assert(index + length - 1 <= array.Length);

            int lo = index;
            int hi = index + length - 1;

            while (lo <= hi)
            {
                int median = (lo + hi) >> 1;
                int v = array[median];

                if (v == value) return median;

                if (v < value)
                    lo = median + 1;
                else
                    hi = median - 1;
            }

            return ~lo;
        }

        /// <summary>
        /// Use this instead of ArrayList.ToArray for autoporting to work.
        /// </summary>
        public static long[] ArrayListToLongArray(ArrayList src)
        {
            long[] result = new long[src.Count];
            for (int i = 0; i < result.Length; i++)
                result[i] = (long)src[i];
            return result;
        }

    }
}
