using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Pal;
using System.Drawing;

namespace Aspose.Diagram.Rendering
{
    /// <summary>
    /// Class that provides getting drawing objects.
    /// </summary>
    internal class StyleHelper
    {

        private static ColorEntryCollection defaultColors;

        static StyleHelper()
        {
            defaultColors = new ColorEntryCollection(null);
            DiagramMaker.SetColors(defaultColors);
        }

        

        #region Color

        /// <summary>
        /// Get hex color from rgb color.
        /// </summary>
        /// <param name="rgbcolor"></param>
        /// <returns></returns>
        public static string GetHexColorFromRGB(string rgbcolor)
        {
            string[] splitRGB = rgbcolor.Replace("(", string.Empty).Replace(")", string.Empty).Replace("RGB", string.Empty).Split(',');
            if (splitRGB.Length == 3)
            {
                Color myColor = Color.FromArgb(System.Convert.ToInt32(splitRGB[0]), System.Convert.ToInt32(splitRGB[1]), System.Convert.ToInt32(splitRGB[2]));
                string hex =PalFormatter.IntToStrX2(myColor.R) + PalFormatter.IntToStrX2(myColor.G) + PalFormatter.IntToStrX2(myColor.B);
                return string.Format("#{0}", hex);
            }
            return string.Empty;
        }
        #endregion Color
    }
}
