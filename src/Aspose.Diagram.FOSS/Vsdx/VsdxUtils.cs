using System;
using System.Globalization;
using System.Text.RegularExpressions;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram
{
    internal class VsdxUtils
    {
        
        public static int CultureNameToLangID(string cultureName)
        {
            CultureInfo culture = CultureInfo.InvariantCulture;
            try
            {
                culture = new CultureInfo(cultureName);
            }
            catch (ArgumentException)
            {
                return ShareConst.IntDefault;
            }
            return culture.LCID;
        }
        public static string CultureNameFromLangID(int id)
        {
            
            CultureInfo culture = CultureInfo.InvariantCulture;
            try
            {
                culture = new CultureInfo(id);
            }
            catch (ArgumentException)
            {
            }
            return culture.Name;
        }
        public static bool TryParseStringBoolValue(string value)
        {
            if (value.ToLower() == VsdxConst.StringTrue)
            {
                return true;
            }
            else if (value.ToLower() == VsdxConst.StringFalse)
            {
                return false;
            }
            else
            {
                double v = MiscUtils.ParseDouble(value);
                return v == 0.0 ? false : true;
            }
        }

        #region Themed workaround
        public static bool IsNull(string value)
        {
            return (value == null);
        }

        public static bool IsInd(string value)
        {
            return (value.IndexOf("-1.#") != -1 );
        }

        public static bool IsNullOrThemed(string value)
        {
            return (value == null || value == VsdxConst.Themed);
        }

        #endregion Themed workaround

        public static bool IsInt(string value)
        {
            Regex regex = new Regex("^[0-9]+$");
            return regex.IsMatch(value);
        }
    }
}
