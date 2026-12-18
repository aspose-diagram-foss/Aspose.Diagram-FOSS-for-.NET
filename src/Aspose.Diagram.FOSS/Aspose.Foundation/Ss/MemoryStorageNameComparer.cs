using System.Collections;

namespace Aspose.Diagram.Ss
{
    /// <summary>
    /// Structured storage elements must be sorted. 
    /// It is very important to sort "correctly" according to the structured storage 
    /// rules, otherwise the produced file will not be valid.
    /// </summary>
    internal class MemoryStorageNameComparer : IComparer
    {
        int IComparer.Compare(object x, object y)
        {
            string s1 = x as string;
            string s2 = y as string;

            // First compare the length, the shorter string is considered smaller.
            int result = s1.Length.CompareTo(s2.Length);
            if (result == 0)
            {
                // Now compare the name itself, but take care.

                // First of all, the compare is case insensitive, but I cannot use 
                // string.Compare because it incorrectly compares some special
                // characters like 0x01, 0x03 and 0x05 that occur in stream names.

                // Also, the underscore character is considered greater than all alpha chars.

                // The simplest solution is to convert all to upper case (not lowercase)
                // and compare ordinal values of the characters.

                // Converting to upper case is important because it ensures that the underscore
                // character is treated as greater than all alpha chars.

                return string.CompareOrdinal(s1.ToUpper(), s2.ToUpper());
            }
            return result;
        }
    }
}
