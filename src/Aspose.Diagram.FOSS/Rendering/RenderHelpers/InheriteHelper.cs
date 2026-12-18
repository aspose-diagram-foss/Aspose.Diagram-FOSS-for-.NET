namespace Aspose.Diagram.Rendering
{
    /// <summary>
    /// Helps to inherit properties of different types.
    /// </summary>
    internal class InheriteHelper
    {

        public static int AddCoordinateByType(Geom geom, Coordinate coord)
        {
            if (coord is MoveTo)
                return geom.CoordinateCol.Add((MoveTo)coord);
            if (coord is LineTo)
                return geom.CoordinateCol.Add((LineTo)coord);
            if (coord is RelMoveTo)
                return geom.CoordinateCol.Add((RelMoveTo)coord);
            if (coord is RelLineTo)
                return geom.CoordinateCol.Add((RelLineTo)coord);
            if (coord is RelEllipticalArcTo)
                return geom.CoordinateCol.Add((RelEllipticalArcTo)coord);
            if (coord is ArcTo)
                return geom.CoordinateCol.Add((ArcTo)coord);
            if (coord is InfiniteLine)
                return geom.CoordinateCol.Add((InfiniteLine)coord);
            if (coord is Ellipse)
                return geom.CoordinateCol.Add((Ellipse)coord);
            if (coord is EllipticalArcTo)
                return geom.CoordinateCol.Add((EllipticalArcTo)coord);
            if (coord is SplineStart)
                return geom.CoordinateCol.Add((SplineStart)coord);
            if (coord is SplineKnot)
                return geom.CoordinateCol.Add((SplineKnot)coord);
            if (coord is PolylineTo)
                return geom.CoordinateCol.Add((PolylineTo)coord);
            if (coord is NURBSTo)
                return geom.CoordinateCol.Add((NURBSTo)coord);
            if (coord is RelCubBezTo)
                return geom.CoordinateCol.Add((RelCubBezTo)coord);
            if (coord is RelQuadBezTo)
                return geom.CoordinateCol.Add((RelQuadBezTo)coord);

            return geom.CoordinateCol.Count;
        }
        
    }
}