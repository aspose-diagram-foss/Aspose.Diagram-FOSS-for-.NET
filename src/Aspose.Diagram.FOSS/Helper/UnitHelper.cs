namespace Aspose.Diagram
{
    internal class UnitHelper
    {
        internal static double EMUsPerPt = 12700;
        internal static int PositiveFixedAnglePerDegree = 60000;

        internal static double EmuToPt(int w)
        {
            return w / EMUsPerPt;
        }
        
        internal static int PtToEmu(double w)
        {
            return (int)(w * EMUsPerPt + 0.5);
        }
        
        internal static double From60000ths(int r)
        {
            return (double)r / PositiveFixedAnglePerDegree;
        }
        internal static int To60000ths(double r)
        {
            return (int)(r * PositiveFixedAnglePerDegree);
        }
        
    }
}
