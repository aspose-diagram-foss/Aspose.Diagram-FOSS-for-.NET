using System.Globalization;

namespace Aspose.Diagram.Pal
{
    /// <summary>
    /// Port this class manually to Java.
    /// </summary>
    internal class PalCharacter
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private PalCharacter()
        {
        }

        public static char ToUpperInvariant(char c)
        {
            return char.ToUpper(c, CultureInfo.InvariantCulture);
        }

        public static char ToLowerInvariant(char c)
        {
            return char.ToLower(c, CultureInfo.InvariantCulture);
        }

    }
}
