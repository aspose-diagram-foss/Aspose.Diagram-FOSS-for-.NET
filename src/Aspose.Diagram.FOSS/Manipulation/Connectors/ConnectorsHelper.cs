using System;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Provide functionality to connect 2 shapes via connector.
    /// </summary>
    internal class ConnectorsHelper
    {
        #region Internal methods

        internal static void CreateStraightConnector(Shape connector)
        {
            connector.Geoms.Clear();
            Geom shapeGeom = new Geom();
            shapeGeom.IX = connector.Geoms.Add(shapeGeom);
            MoveTo moveTo = new MoveTo();
            moveTo.X.Value = 0;
            moveTo.Y.Value = 0;
            moveTo.IX = connector.Geoms[0].CoordinateCol.Add(moveTo) + 1;
            LineTo lineTo = new LineTo();
            lineTo.X.Value = connector.XForm1D.EndX.Value - connector.XForm1D.BeginX.Value;
            lineTo.Y.Value = connector.XForm1D.EndY.Value - connector.XForm1D.BeginY.Value;// +pinY;
            lineTo.IX = connector.Geoms[0].CoordinateCol.Add(lineTo) + 1;

            connector.XForm.Width.Value = lineTo.X.Value;
            connector.XForm.Height.Value = lineTo.Y.Value;
            connector.XForm.LocPinX.Value = lineTo.X.Value/2;

            if (connector.MasterShape != null&& connector.MasterShape.Geoms!=null)
            {
                for (int i = 2; i < connector.MasterShape.Geoms[0].CoordinateCol.Count; i++)
                {
                    LineTo lt = new LineTo();
                    lt.Del = BOOL.True;
                    lt.IX = connector.Geoms[0].CoordinateCol.Add(lt) + 1;

                }
            }
        }

        internal static void CreateRightAngleConnector(Shape connector)
        {
            connector.Geoms.Clear();
            Geom shapeGeom = new Geom();
            shapeGeom.IX = connector.Geoms.Add(shapeGeom);
            MoveTo moveTo = new MoveTo();
            moveTo.X.Value = 0;
            moveTo.Y.Value = 0;
            moveTo.IX = connector.Geoms[0].CoordinateCol.Add(moveTo) + 1;
            LineTo lineTo1 = new LineTo();
            lineTo1.X.Value = connector.TextXForm.TxtPinX.Value;
            lineTo1.Y.Value = -connector.XForm.LocPinX.Value /10;
            lineTo1.IX = connector.Geoms[0].CoordinateCol.Add(lineTo1) + 1;
            LineTo lineTo2 = new LineTo();
            lineTo2.X.Value = connector.TextXForm.TxtPinX.Value;
            lineTo2.Y.Value = connector.XForm.Height.Value;
            lineTo2.IX = connector.Geoms[0].CoordinateCol.Add(lineTo2) + 1;
            LineTo lineTo3 = new LineTo();
            lineTo3.X.Value = connector.XForm.Width.Value;
            lineTo3.Y.Value = connector.XForm.Height.Value;
            lineTo3.IX = connector.Geoms[0].CoordinateCol.Add(lineTo3) + 1;
        }
        internal static void CreateCurvedLinesConnector(Shape connector)
        {
            connector.Geoms.Clear();
            Geom shapeGeom = new Geom();
            shapeGeom.IX = connector.Geoms.Add(shapeGeom);
            MoveTo moveTo = new MoveTo();
            moveTo.X.Value = 0;
            moveTo.Y.Value = 0;
            moveTo.IX = connector.Geoms[0].CoordinateCol.Add(moveTo) + 1;
            NURBSTo nurbsTo = new NURBSTo();
            nurbsTo.X.Value = connector.XForm.Width.Value;
            nurbsTo.Y.Value = connector.XForm.Height.Value;// +pinY;
            nurbsTo.A.Value = 0;
            nurbsTo.B.Value = 1;
            nurbsTo.C.Value = 0;
            nurbsTo.D.Value = 1;
            double lastknot = nurbsTo.X.Value * 0.65;
            nurbsTo.E.Value = "NURBS("+MiscUtils.DoubleToString(lastknot)+",3,0,1,"+ "0.5,0,0,1,"+"0.5,"+ MiscUtils.DoubleToString(nurbsTo.Y.Value)+",0,1" + ")";
            nurbsTo.E.Ufe.Unit = MeasureConst.NURBS;
            nurbsTo.E.Ufe.F = nurbsTo.E.Value;

            nurbsTo.IX = connector.Geoms[0].CoordinateCol.Add(nurbsTo) + 1;
            if (connector.MasterShape != null && connector.MasterShape.Geoms.Count > 0)
            {
                for (int i = 2; i < connector.MasterShape.Geoms[0].CoordinateCol.Count; i++)
                {
                    Coordinate co = (Coordinate)connector.MasterShape.Geoms[0].CoordinateCol[i].Clone();                    
                    co.Del = BOOL.True;
                    connector.Geoms[0].CoordinateCol.Add(co);
                }
            }

        }
        
        internal static bool DoubleEqule(double d1, double d2)
        {
            return Math.Abs(d1 - d2) < 0.000001;
        }
        
        #endregion Internal methods
    }
}
