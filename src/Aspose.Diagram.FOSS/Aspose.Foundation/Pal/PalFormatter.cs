using System;
using System.Globalization;
using Aspose.Diagram.Internal.Rendering;
namespace Aspose.Diagram.Pal
{
    /// <summary>
    /// 
    /// This class provides method to format numbers ands date time values into strings
    /// and also to parse them back into values.
    /// </summary>
    internal class PalFormatter
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private PalFormatter()
        {
        }

        /// <summary>
        /// Formats a DateTime value to XML string and adds the UTC "Z" suffix.
        /// </summary>
        public static string DateTimeToXml(DateTime value)
        {
            return value.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formats an integer value to XML string.
        /// </summary>
        public static string IntToXml(int value)
        {
            return IntToStr(value);
        }

        /// <summary>
        /// Parses an XML string into an integer value.
        /// 
        /// FIX 6000 A document has a value "320.0" in an integer property. This is not valid according to 
        /// the schema but MS Word reads it okay. We used to parse integer strictly and it threw.
        /// Fixed by parsing doubles and casting to int. This is not best, but okay for now.
        /// As a result of the fix returns 0 if cannot parse the string. This is not the best solution of course, but okay for now.
        /// </summary>
        public static int XmlToInt(string val)
        {
            return MiscUtils.CastDoubleToInt(ParseDouble(val));
        }

        /// <summary>
        /// Parses a string into a double value.
        /// 
        /// Returns 0 if cannot parse the string. This is not the best solution of course, but okay for now.
        /// 
        /// Allows leading sign.
        /// Allows leading and trailing spaces.
        /// Allows "." as a decimal point.
        /// Allows exponent.
        /// 
        /// Yes, we do get values with exponents, for example in custom document properties.
        /// </summary>
        public static double ParseDouble(string val)
        {
            double result = TryParseDoubleInvariant(val);
            return Double.IsNaN(result) ? 0 : result;
        }

        /// <summary>
        /// Tries to parse a double with the invariant culture. Returns NaN if cannot parse.
        /// 
        /// Allows leading sign
        /// Allows leading and trailing spaces.
        /// Allows "." as a decimal point.
        /// Allows exponent.
        /// </summary>
        public static double TryParseDoubleInvariant(string s)
        {
            double result;
            return Double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? result : Double.NaN;
        }

        /// <summary>
        /// Parses a string into an integer value.
        /// 
        /// RK This throws when cannot parse. This is inconsistent with <see cref="ParseDouble"/>.
        /// 
        /// Leading sign is allowed.
        /// Leading space is allowed.
        /// Trailing space is allowed.
        /// </summary>
        public static int ParseInt(string val)
        {
            return Int32.Parse(val, NumberStyles.Integer, CultureInfo.InvariantCulture);
        }

        
        /// <summary>
        /// Parses a string into a boolean value.
        /// Allows leading and trailing space. 
        /// Recognized only case-insensitive "true" and "false".
        /// </summary>
        public static bool ParseBoolTrueFalse(string val)
        {
            return Boolean.Parse(val); // This is invariant culture of course.
        }

        

        public static string IntToStr(int val)
        {
            return val.ToString(CultureInfo.InvariantCulture);
        }

        

        /// <summary>
        /// Returns a "1A" string.
        /// </summary>
        public static string IntToStrX2(int val)
        {
            return val.ToString("X2", CultureInfo.InvariantCulture);
        }

        

        /// <summary>
        /// Returns a "123A" string.
        /// </summary>
        public static string IntToStrX4(int val)
        {
            return val.ToString("X4", CultureInfo.InvariantCulture);
        }

        
        
    }
}
