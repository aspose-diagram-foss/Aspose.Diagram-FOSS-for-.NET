using System.Collections;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// You need to use this comparer when all of the following is true:
    /// 1. You need to create a <see cref="SortedList"/> with case-sensitive string keys.
    /// 2. You will export this list to document formats that have text golds.
    /// 
    /// This comparer implements string compare using Unicode character values exactly the way strings 
    /// are sorted in Java. If you don't use this comparer, then golds in .NET and Java could be different 
    /// because .NET default string sorting algorithm is different (it looks more like case-insensitive).
    /// 
    /// <seealso cref="StringOrdinalIgnoreCaseComparer"/>
    /// </summary>
    internal class StringOrdinalComparer : IComparer
    {
        /// <summary>
        /// Use the singleton instance instead.
        /// </summary>
        private StringOrdinalComparer()
        {
        }

        public int Compare(object a, object b)
        {
            return string.CompareOrdinal((string)a, (string)b);
        }

        /// <summary>
        /// Do not create instances of this class. Use this instance instead.
        /// </summary>
        public static readonly IComparer Default = new StringOrdinalComparer();
    }
}
