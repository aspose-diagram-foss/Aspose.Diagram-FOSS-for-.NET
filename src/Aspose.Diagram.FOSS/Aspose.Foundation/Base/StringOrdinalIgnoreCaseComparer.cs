using System.Collections;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// A completementary class to <see cref="StringOrdinalComparer"/>.
    /// Use this class when you need to create a <see cref="SortedList"/> with case-insensitive 
    /// string keys and you will export this list to document formats that have text golds.
    /// </summary>
    internal class StringOrdinalIgnoreCaseComparer : IComparer
    {
        /// <summary>
        /// Use the singleton instance instead.
        /// </summary>
        private StringOrdinalIgnoreCaseComparer()
        {
        }

        public int Compare(object a, object b)
        {
            // Object equality and null string comparision used only in .Net. Taken from Rotor's String.Compare():
            // Our (.Net) paradigm is that null sorts less than any other string and
            // that two nulls sort as equal. (sk plus: two equal constant strings always stored in a single object).
            if (a == b)
                return 0;
            if (a == null)
                return (-1);    // null < non-null
            if (b == null)
                return (1);     // non-null > null

            string s1 = (string)a;
            string s2 = (string)b;
            int n1 = s1.Length;
            int n2 = s2.Length;

            for (int i1 = 0, i2 = 0; i1 < n1 && i2 < n2; i1++, i2++)
            {
                int c1 = s1[i1];
                int c2 = s2[i2];

                // Case-insensitive comparison of ascii chars taken from Rotor COMString::CaseInsensitiveCompHelper.
                if ((c1 | c2) <= 0x7F)
                {
                    // uppercase both chars.
                    if (c1 >= 'a' && c1 <= 'z')
                        c1 ^= 0x20;
                    if (c2 >= 'a' && c2 <= 'z')
                        c2 ^= 0x20;

                    // Return the (case-insensitive) difference between them.
                    if (c1 != c2)
                        return c1 - c2;
                }
                else
                {
                    // Non-ascii chars comparision. Added for compatibility. 
                    // Code taken from java.lang.String.CaseInsensitiveComparator.
                    if (c1 != c2)
                    {
                        c1 = PalCharacter.ToUpperInvariant((char)c1);
                        c2 = PalCharacter.ToUpperInvariant((char)c2);
                        if (c1 != c2)
                        {
                            c1 = PalCharacter.ToLowerInvariant((char)c1);
                            c2 = PalCharacter.ToLowerInvariant((char)c2);
                            if (c1 != c2)
                                return c1 - c2;
                        }
                    }
                }
            }

            return n1 - n2;
        }

        /// <summary>
        /// Do not create instances of this class. Use this instance instead.
        /// </summary>
        public static readonly IComparer Default = new StringOrdinalIgnoreCaseComparer();
    }
}
