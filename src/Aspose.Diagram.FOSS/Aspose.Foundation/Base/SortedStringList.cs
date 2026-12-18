using System.Collections;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Uses this class instead of <see cref="SortedList"/> whenever you need a sorted list with string keys.
    /// This class simplifies creation and ensures that sort order is same as in Java.
    /// </summary>
    internal class SortedStringList : SortedList
    {
        /// <summary>
        /// Creates a case-sensitive sorted list.
        /// </summary>
        public SortedStringList() : this(true)
        {
        }

        /// <summary>
        /// Creates a case-sensitive or case-insensitive string list.
        /// </summary>
        public SortedStringList(bool isCaseSensitive) :
            base(isCaseSensitive ? StringOrdinalComparer.Default : StringOrdinalIgnoreCaseComparer.Default)
        {
        }
    }
}
