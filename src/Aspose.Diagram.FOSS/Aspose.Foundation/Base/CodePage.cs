using System.Collections;
using System.Text;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Constants and utility methods for code pages and font character sets.
    /// </summary>
    internal class CodePage
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private CodePage()
        {
        }

        public const int SymbolCharSet = 2;

        /// <summary>
        /// 437 MS-DOS Latin US
        /// </summary>
        public const int DosLatinUSCodePage = 437;
        /// <summary>
        /// 850 MS-DOS Latin 1
        /// </summary>
        public const int DosLatin1CodePage = 850;
        /// <summary>
        /// 1200
        /// </summary>
        public const int CodePageUtf16 = 1200;
        /// <summary>
        /// 1201
        /// </summary>
        public const int CodePageUtf16BE = 1201;
        /// <summary>
        /// 1252 Windows ANSI code page.
        /// </summary>
        public const int WindowsLatin1CodePage = 1252;
        /// <summary>
        /// 10000
        /// </summary>
        public const int MacintoshRomanCodePage = 10000;
        /// <summary>
        /// 12000
        /// </summary>
        public const int CodePageUtf32 = 12000;
        /// <summary>
        /// 12001
        /// </summary>
        public const int CodePageUtf32BE = 12001;
        /// <summary>
        /// 65000
        /// </summary>
        public const int CodePageUtf7 = 65000;
        /// <summary>
        /// 65001
        /// </summary>
        public const int CodePageUtf8 = 65001;


        static CodePage()
        {
        }

        /// <summary>
        /// Returns BOM for UTF-7. .NET doesn't know it. See gUtf7Bom.
        /// </summary>
        public static byte[] Utf7Bom
        {
            get { return gUtf7Bom; }
        }

        /// <summary>
        /// .NET doesn't define UTF-7 BOM (signature) and doesn't cut it from stream.
        /// We have to skip it manually.
        /// Seen here: http://blogs.msdn.com/oldnewthing/archive/2004/03/24/95235.aspx
        /// See also: http://en.wikipedia.org/wiki/Byte-order_mark
        /// UTF-7 can have 5 different BOMs. And 4 of them depend on the first data (non-BOM) byte.
        /// I've never seen samples of 4-byte BOMS so supported just this one.
        /// UTF-7 itself is pretty rare and archaic.
        /// </summary>
        private static readonly byte[] gUtf7Bom = new byte[] { 0x2B, 0x2F, 0x76, 0x38, 0x2D };
        
    }
}
