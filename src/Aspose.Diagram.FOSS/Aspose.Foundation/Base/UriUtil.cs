using System.Text;

namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// RK I would have preferred using only System.Uri to deal with URIs, but unfortunately
    /// System.Uri does not support relative URIs and we can encounter relative URIs in Word documents.
    /// This is a set of utility functions that we use to deal with URIs in Word documents.
    /// 
    /// There is a problem with naming. Strictly speaking, a URIs are like these:
    /// http://example/resource.txt#frag01 
    /// ../../../resource.txt
    /// 
    /// But MS Word can store either a URI, an absolute DOS file path or UNC file path in a single field. 
    /// Therefore it requires some logic when handling. For example, we should escape/unescape URI only, 
    /// never DOS or UNC path. 
    /// 
    /// So how should I call a value that can be URI, DOS or UNC path? In this code, I call them Href.
    /// </summary>
    internal
    class UriUtil
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private UriUtil()
        {
        }

        /// <summary>
        /// Makes full uri path from base uri and given uri. Leaves escaped characters 'as is'.
        /// <seealso cref="ConstructUnescapedAbsoluteUri"/>.
        /// </summary>
        public static string ConstructAbsoluteUri(string baseUri, string originalUri)
        {
            return IsAbsoluteHref(originalUri) ? originalUri : CombineHref(baseUri, originalUri);
        }

        /// <summary>
        /// Makes full uri path from base uri and given uri. Unescapes the result.
        /// <seealso cref="ConstructAbsoluteUri"/>.
        /// </summary>
        public static string ConstructUnescapedAbsoluteUri(string baseUri, string originalUri)
        {
            originalUri = UnescapeHref(originalUri);
            return IsAbsoluteHref(originalUri) ? originalUri : CombineHref(baseUri, originalUri);
        }

        

        /// <summary>
        /// Returns true if the URI, UNC path or file path is absolute (rooted).
        /// 
        /// This method is useful to call before trying to construct a .NET Uri object because
        /// the .NET Uri object will throw if the uri is relative.
        /// </summary>
        public static bool IsAbsoluteHref(string href)
        {
            return
                IsHrefWithScheme(href) ||
                IsAbsoluteLocalFilePath(href) ||
                IsUncPath(href);
        }

        /// <summary>
        /// Returns true if the string seems to be a URI with a scheme.
        /// </summary>
        public static bool IsHrefWithScheme(string href)
        {
            // Example: http://myserver/myfolder/myfile.doc returns true,
            // but X:\test\test.txt returns false;
            return (href.IndexOf(':') > 1);
        }

        /// <summary>
        /// Returns true if the string seems to be a an absolute local file path or UNC path.
        /// </summary>
        public static bool IsFilePath(string href)
        {
            return IsAbsoluteLocalFilePath(href) || IsUncPath(href);
        }

        /// <summary>
        /// Returns true if the string seems to be an absolute local file path.
        /// </summary>
        public static bool IsAbsoluteLocalFilePath(string href)
        {
            // Example: X:\MyFolder\MyFile.doc
            return (href.Length > 2) && IsDriveLetter(href[0]) && (href[1] == ':') && ((href[2] == '\\') || (href[2] == '/'));
        }

        /// <summary>
        /// Returns true if the string seems to be a UNC path.
        /// </summary>
        public static bool IsUncPath(string href)
        {
            // Example: \\myserver\myfolder\myfile.doc
            return href.StartsWith("\\\\");
        }

        

        private static bool IsDriveLetter(char c)
        {
            return ((c >= 'a') && (c <= 'z')) || ((c >= 'A') && (c <= 'Z'));
        }

        /// <summary>
        /// The base uri can be a local or remote uri. 
        /// I'm not using the Uri class because if baseUri does not end with a slash, 
        /// its ctor will treat the last subfolder as the file name.
        /// </summary>
        public static string CombineHref(string basePart, string relativePart)
        {
            if (!MiscUtils.HasChars(basePart))
                return relativePart;

            // This is our best guess at using the correct path separator.
            // If there are forward slashes already, use one of them, otherwise use backward slash,
            string separator;
            if (basePart.IndexOf(@"\") != -1)	
                separator = @"\";
            else
                separator = @"/";

            if (basePart.EndsWith(separator))
                return basePart + relativePart;
            else
                return basePart + separator + relativePart;
        }

        

        /// <summary>
        /// Returns true if the string starts with the "#" sign.
        /// </summary>
        public static bool IsSubAddressOnly(string href)
        {
            return href.StartsWith("#");
        }

        /// <summary>
        /// Escapes the specified string if it needs escaping and is not already escaped.
        /// </summary>
        public static string EscapeHref(string href)
        {
            return IsHrefThatNeedsEscaping(href) ? EscapeHrefAnyway(href) : href;
        }

        /// <summary>
        /// Escapes the specified string.
        /// </summary>
        public static string EscapeHrefAnyway(string href)
        {
            StringBuilder builder = new StringBuilder();
            int index = 0;

            while (index < href.Length)
            {
                char ch = href[index];

                if (IsCharThatNeedsEscaping(ch))
                {
                    builder.Append(EscapeChar(ch));
                }
                else
                {
                    builder.Append(ch);
                }

                index++;
            }

            return builder.ToString();
        }

        /// <summary>
        /// Unescapes provided string if it needs unescaping.
        /// </summary>
        public static string UnescapeHref(string href)
        {
            if (!MiscUtils.HasChars(href))
                return href;

            StringBuilder builder = new StringBuilder();

            int index = 0;

            while (index < href.Length)
            {
                char ch = href[index];
                
                if ((ch == '%') && (index + 2 < href.Length))
                {
                    string escapeString = href.Substring(index, 3);

                    if (IsEscapedCharString(escapeString))
                    {
                        builder.Append(UnescapeCharString(escapeString));
                        index += 3;
                        continue;
                    }
                }

                builder.Append(ch);

                index++;
            }

            return builder.ToString();
        }

        private static bool IsCharThatNeedsEscaping(char ch)
        {
            return gCharsThatAreEscapedInUri.IndexOf(ch) >= 0; 
        }

        /// <summary>
        /// Checks if the provided path string is escaped or does not need escaping.
        /// </summary>
        private static bool IsHrefThatNeedsEscaping(string href)
        {
            // Check if path string is empty or null.
            if (!MiscUtils.HasChars(href))
                return false;

            /// Local file and UNC paths do not need escaping.
            if (IsAbsoluteLocalFilePath(href) || IsUncPath(href))
                return false;

            // Check if path string contains characters invalid for escaped URI.
            if (href.IndexOfAny(gCharsNotValidInEscapedUri) >= 0)
                return true;

            // Check if all '%' characters correspond to valid URI escapes.
            for (int i = 0; i < href.Length; i++)
            {
                if ((href[i] == '%') && (i + 2 < href.Length))
                {
                    if (!IsEscapedCharString(href.Substring(i, 3)))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if the provided string is an escaped char.
        /// </summary>
        private static bool IsEscapedCharString(string s)
        {
            return (s.Length == 3) && (s[0] == '%') && MiscUtils.IsHexDigit(s[1]) && MiscUtils.IsHexDigit(s[2]);
        }

        private static char UnescapeCharString(string s)
        {
            return (char)(MiscUtils.HexCharToDigit(s[1]) * 0x10 + MiscUtils.HexCharToDigit(s[2]));
        }

        

        public static string ReplaceEscapeChars(string value)
        {
            if (value == null)
            {
                return "";
            }
            value = value.Replace("&amp;", "&");
            value = value.Replace("&lt;","<");
            value = value.Replace("&gt;", ">");
            return value;
        }


        private static string EscapeChar(char ch)
        {
            StringBuilder builder = new StringBuilder(3);
            builder.Length = 3;
            builder[0] = '%';
            builder[1] = gHexUpperChars[(ch & 0xf0) >> 4];
            builder[2] = gHexUpperChars[ch & 0x0f];
            return builder.ToString();
        }

        private static readonly char[] gHexUpperChars = {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};
        private const string gCharsThatAreEscapedInUri =  " <>{}|^[]`\"%";
        private static readonly char[] gCharsNotValidInEscapedUri = {' ', '<', '>', '{', '}', '|', '^', '[', ']', '`', '\"'};
    }
}
