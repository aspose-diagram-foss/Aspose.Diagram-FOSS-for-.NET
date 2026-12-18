namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Provides helper functions to convert between various measurement units.
    /// </summary>
    internal class ConvertUtilCore
    {
        /// <summary>
        /// No ctor.
        /// </summary>
        private ConvertUtilCore()
        {
        }

        /// <summary>
        /// Converts points to pixels at the specified pixel resolution.
        /// </summary>
        /// <param name="points">The value to convert.</param>
        /// <param name="resolution">The dpi (dots per inch) resolution.</param>
        /// <remarks>
        /// 1 inch equals 72 points.
        /// </remarks>
        public static double PointToPixel(double points, double resolution)
        {
            return (points / PointsPerInch) * resolution;
        }
        

        /// <summary>
        /// Converts points to inches.
        /// </summary>
        /// <param name="points">The value to convert.</param>
        /// <remarks>
        /// 1 inch equals 72 points.
        /// </remarks>
        public static double PointToInch(double points)
        {
            return points / PointsPerInch;
        }

        public const double MmPerInch = 25.4;
        
        public const double PointsPerInch = 72.0;
        
        
        
        public const double FeetPerInch = 12.0;
        
    }
}
