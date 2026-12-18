namespace Aspose.Diagram.Internal.Rendering
{
    /// <summary>
    /// Provides various mathematical functions missed from the System.Math class.
    /// </summary>
    internal class MathUtil
    {
        private MathUtil()
        {
        }

        public static double DegreesToRadians(double degrees)
        {
            return (System.Math.PI / 180) * degrees;
        }
        

        public static double MilimetersToInh(double milimeters)
        {
            return (milimeters / 25.40);
        }
    }
}
