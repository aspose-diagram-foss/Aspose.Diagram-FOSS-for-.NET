using System;
using System.Globalization;
namespace Aspose.Diagram.Pal
{
    /// <summary>
    /// Port this class manually to Java.
    /// </summary>
    internal class PalString
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private PalString()
        {
        }


        /// <summary>
        /// Compares strings using case insensitive compare and returns true if they are same.
        /// Use this method because it works for .NET 2.0 and .NET 1.1 and Java.
        /// 
        /// RK See a comment in the above method about culture-sensitive comparison vs ordinal comparison.
        /// </summary>
        public static bool EqualsIgnoreCase(string a, string b)
        {
            return (String.Compare(a, b, true) == 0);
        }

        
    }
}
