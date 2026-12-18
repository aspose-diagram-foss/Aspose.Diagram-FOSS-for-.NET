using System;
using Aspose.Diagram.Rendering;
using Aspose.Diagram.Internal.Rendering;
using System.Drawing;

namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// Provide settings position and geoms for newly created shape.
    /// </summary>
    internal class GeomsHelper
    {
        public static void AddEllipse(Shape shape,double pinx,double piny,double width,double height)
        {
            Geom shapeGeom = new Geom();
            Ellipse coord = new Ellipse();
            coord.X.Value = width/2;
            coord.X.Ufe.F = "Width*0.5";

            coord.Y.Ufe.F = "Height*0.5";
            coord.Y.Value = height/2;

            coord.A.Value = width;
            coord.A.Ufe.F = "Width*1";

            coord.B.Value = height / 2;
            coord.B.Ufe.F = "Height*0.5";

            coord.C.Value = width / 2;
            coord.C.Ufe.F = "Width*0.5";

            coord.D.Value = height;
            coord.D.Ufe.F = "Height*1";
            coord.IX = shapeGeom.CoordinateCol.Add(coord) + 1;
       
            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }

        public static void AddLineTo(Shape shape, PointF[] points)
        {
            Geom shapeGeom = new Geom();
            MoveTo movetoCoord = new MoveTo();
            movetoCoord.X.Value = points[0].X;
            if (shape.XForm.Width.Value != 0)
            {
                movetoCoord.X.Ufe.F = "Width*" + MiscUtils.DoubleToString(movetoCoord.X.Value / shape.XForm.Width.Value);
            }
            movetoCoord.Y.Value = points[0].Y;
            if (shape.XForm.Height.Value != 0)
            {
                movetoCoord.Y.Ufe.F = "Height*" + MiscUtils.DoubleToString(movetoCoord.Y.Value / shape.XForm.Height.Value);
            }
            movetoCoord.IX = shapeGeom.CoordinateCol.Add(movetoCoord) + 1;
      
            for (int i = 1; i < points.Length; i++)
            {
                LineTo transformedCoord = new LineTo();
                transformedCoord.X.Value = points[i].X;
                if (shape.XForm.Width.Value != 0)
                {
                    transformedCoord.X.Ufe.F = "Width*" + MiscUtils.DoubleToString(transformedCoord.X.Value / shape.XForm.Width.Value);
                }
                transformedCoord.Y.Value = points[i].Y;
                if (shape.XForm.Height.Value != 0)
                {
                    transformedCoord.Y.Ufe.F = "Height*" + MiscUtils.DoubleToString(transformedCoord.Y.Value / shape.XForm.Height.Value);
                }
                transformedCoord.IX = shapeGeom.CoordinateCol.Add(
    transformedCoord) + 1;
            }

            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }

        public static void AddRectangle(Shape shape)
        {
            Geom shapeGeom = new Geom();
            RelMoveTo movetoCoord = new RelMoveTo();
            movetoCoord.X.Value = 0;
            movetoCoord.Y.Value = 0;
            movetoCoord.IX = shapeGeom.CoordinateCol.Add(movetoCoord) + 1;


            RelLineTo linetoCoord = new RelLineTo();
            linetoCoord.X.Value = 1;
            linetoCoord.Y.Value = 0;
            linetoCoord.IX = shapeGeom.CoordinateCol.Add(linetoCoord) + 1;


            linetoCoord = new RelLineTo();
            linetoCoord.X.Value = 1;
            linetoCoord.Y.Value = 1;
            linetoCoord.IX = shapeGeom.CoordinateCol.Add(linetoCoord) + 1;

            linetoCoord = new RelLineTo();
            linetoCoord.X.Value = 0;
            linetoCoord.Y.Value = 1;
            linetoCoord.IX = shapeGeom.CoordinateCol.Add(linetoCoord) + 1;

            linetoCoord = new RelLineTo();
            linetoCoord.X.Value = 0;
            linetoCoord.Y.Value = 0;
            linetoCoord.IX = shapeGeom.CoordinateCol.Add(linetoCoord) + 1;
            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }
        public static void AddPolyLineTo(Shape shape, PointF[] points)
        {
            if (points == null || points.Length == 0)
                return;
            Geom shapeGeom = new Geom();
            MoveTo movetoCoord = new MoveTo();
            movetoCoord.X.Value =  points[0].X;
            movetoCoord.X.Ufe.F = "Width*" + MiscUtils.DoubleToString(movetoCoord.X.Value / shape.XForm.Width.Value);
            movetoCoord.Y.Value =  points[0].Y;
            movetoCoord.Y.Ufe.F = "Height*" + MiscUtils.DoubleToString(movetoCoord.Y.Value / shape.XForm.Height.Value);
            movetoCoord.IX = shapeGeom.CoordinateCol.Add(movetoCoord) + 1;

            PolylineTo transformedCoord = new PolylineTo();
            transformedCoord.X.Value = points[points.Length - 1].X;
            transformedCoord.X.Ufe.F = "Width*" + MiscUtils.DoubleToString(transformedCoord.X.Value / shape.XForm.Width.Value);
            transformedCoord.Y.Value = points[points.Length - 1].Y;
            transformedCoord.Y.Ufe.F = "Height*" + MiscUtils.DoubleToString(transformedCoord.Y.Value / shape.XForm.Height.Value);
            transformedCoord.A.Value = "POLYLINE(1,1,";
            for (int i = 0; i < points.Length; i++)
            {
                transformedCoord.A.Value += MiscUtils.DoubleToString(points[i].X);
                transformedCoord.A.Value += ",";
                transformedCoord.A.Value += MiscUtils.DoubleToString(points[i].Y);
                if (i != points.Length - 1)
                {
                    transformedCoord.A.Value += ",";
                }
            }
            transformedCoord.A.Value += ")";
            transformedCoord.A.Ufe.F = transformedCoord.A.Value;
            transformedCoord.A.Ufe.Unit = MeasureConst.POLYLINE;
            transformedCoord.IX = shapeGeom.CoordinateCol.Add(
                transformedCoord) + 1;

            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }
        public static void AddSpline(Shape shape, PointF[] points)
        {
            Geom shapeGeom = new Geom();
            shapeGeom.NoFill.Value = BOOL.True;
            MoveTo movetoCoord = new MoveTo();
            movetoCoord.X.Value = points[0].X;
            movetoCoord.Y.Value = points[0].Y;
            movetoCoord.IX = shapeGeom.CoordinateCol.Add(movetoCoord) + 1;

            SplineStart transformedCoord = new SplineStart();
            transformedCoord.X.Value = points[1].X;
            transformedCoord.Y.Value = points[1].Y;
            transformedCoord.A.Value = 0;
            transformedCoord.B.Value = 0;
            transformedCoord.C.Value = 3;
            transformedCoord.D.Value = 3;

            transformedCoord.IX = shapeGeom.CoordinateCol.Add(transformedCoord) + 1;
            for (int i = 2; i < points.Length; i++)
            {
                SplineKnot knot = new SplineKnot();
                knot.X.Value = points[i].X;
                knot.Y.Value = points[i].Y;
                knot.A.Value = 0;
                knot.IX = shapeGeom.CoordinateCol.Add(knot) + 1;
            }


            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }
        public static void AddBezier(Shape shape, PointF[] points)
        {
            Geom shapeGeom = new Geom();
            MoveTo movetoCoord = new MoveTo();
            movetoCoord.X.Value = points[0].X;
            movetoCoord.Y.Value = points[0].Y;
            movetoCoord.IX = shapeGeom.CoordinateCol.Add(movetoCoord) + 1;

            RelCubBezTo transformedCoord = new RelCubBezTo();
            transformedCoord.X.Value = points[0].X;
            transformedCoord.Y.Value = points[0].Y;

            transformedCoord.A.Value = points[1].X;
            transformedCoord.B.Value = points[1].Y;
            transformedCoord.C.Value = points[2].X;
            transformedCoord.D.Value = points[2].Y;

            transformedCoord.IX = shapeGeom.CoordinateCol.Add(transformedCoord) + 1;
            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);
        }

        
        /// <summary>
        /// Create shape's Geoms by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        public static void CreateShapeControlsF(Shape shape, VariablesKeeper variables)
        {
            if ((shape.MasterShape == null) || shape.MasterShape.Controls==null || (shape.MasterShape.Controls.Count == 0))
            {
                return;
            }
            if(shape.Controls != null)
                shape.Controls.Clear();
            foreach (Control masterControl in shape.MasterShape.Controls)
            {
                Control newControl = CreateShapeControl(masterControl, variables);
                newControl.ID = shape.Controls.Add(newControl) + 1;
            }
        }

        private static Control CreateShapeControl(Control masterControl, VariablesKeeper variables)
        {
            Control newControl = new Control();
            FormulasParser parser = new FormulasParser(variables);
            newControl.Name = masterControl.Name;
            newControl.X.Value = parser.Parse(masterControl.X.Ufe, masterControl.X.Value);
            newControl.Y.Value = parser.Parse(masterControl.Y.Ufe, masterControl.Y.Value);
            newControl.XDyn.Value = parser.Parse(masterControl.XDyn.Ufe, masterControl.XDyn.Value);
            newControl.YDyn.Value = parser.Parse(masterControl.YDyn.Ufe, masterControl.YDyn.Value);

            newControl.XCon.Value = masterControl.XCon.Value;
            newControl.YCon.Value = masterControl.YCon.Value;
            return newControl;
        }

        /// <summary>
        /// Set shape's position by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        public static void SetShapePositionF(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            Shape master = shape.MasterShape != null ? shape.MasterShape : shape;

            shape.XForm.LocPinX.Value = parser.Parse(master.XForm.LocPinX.Ufe,
                master.XForm.LocPinX.Value);
            shape.XForm.LocPinY.Value = parser.Parse(master.XForm.LocPinY.Ufe,
                master.XForm.LocPinY.Value);
        }

        /// <summary>
        /// Create shape's XForm by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        public static void CreateShapeXFormF(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            Shape master = shape.MasterShape != null ? shape.MasterShape : shape;
            shape.XForm.Width.Value = parser.Parse(master.XForm.Width.Ufe,
             master.XForm.Width.Value);
            shape.XForm.PinX.Value = parser.Parse(master.XForm.PinX.Ufe,
                master.XForm.PinX.Value);
            shape.XForm.PinY.Value = parser.Parse(master.XForm.PinY.Ufe,
                master.XForm.PinY.Value);

            shape.XForm.Height.Value = parser.Parse(master.XForm.Height.Ufe,
                master.XForm.Height.Value);
            variables.AddShapeRecords(shape);
            shape.XForm.LocPinX.Value = parser.Parse(master.XForm.LocPinX.Ufe,
                master.XForm.LocPinX.Value);
            shape.XForm.LocPinY.Value = parser.Parse(master.XForm.LocPinY.Ufe,
                master.XForm.LocPinY.Value);
            variables.AddShapeRecords(shape);
            shape.XForm.Angle.Value = parser.Parse(master.XForm.Angle.Ufe,
                master.XForm.Angle.Value);

        }

        /// <summary>
        /// Create shape's XForm by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        public static void CreateShapeTextXFormF(Shape shape, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            Shape master = shape.MasterShape != null ? shape.MasterShape : shape;
            if (master.TextXForm == null)
                return;
            if (shape.TextXForm.TxtPinX.IsDefault)
            {
                shape.TextXForm.TxtPinX.Value = parser.Parse(master.TextXForm.TxtPinX.Ufe,master.TextXForm.TxtPinX.Value);
            }
            if (shape.TextXForm.TxtPinY.IsDefault)
            {
                shape.TextXForm.TxtPinY.Value = parser.Parse(master.TextXForm.TxtPinY.Ufe,
                    master.TextXForm.TxtPinY.Value);
            }

            FormulasHelper.SetInheritedFormulas(shape.TextXForm);
            if (shape.TextXForm.TxtWidth.IsDefault)
            {
                shape.TextXForm.TxtWidth.Value = parser.Parse(master.TextXForm.TxtWidth.Ufe,
                    master.TextXForm.TxtWidth.Value);
            }
            if (master.TextXForm.TxtHeight.Ufe.F != "TEXTHEIGHT(TheText,TxtWidth)")
            {
                shape.TextXForm.TxtHeight.Value = parser.Parse(master.TextXForm.TxtHeight.Ufe,
                    master.TextXForm.TxtHeight.Value);
            }
            variables.AddShapeRecords(shape);

            shape.TextXForm.TxtLocPinX.Value = shape.TextXForm.TxtWidth.Value/2;
            if (!shape.TextXForm.TxtHeight.IsDefault)
            {
                shape.TextXForm.TxtLocPinY.Value = shape.TextXForm.TxtHeight.Value / 2;
            }
            
            variables.AddShapeRecords(shape);
            shape.TextXForm.TxtAngle.Value = parser.Parse(master.TextXForm.TxtAngle.Ufe,
                master.TextXForm.TxtAngle.Value);

            FormulasHelper.SetEmptyFormulas(shape.TextXForm.TxtWidth);
            FormulasHelper.SetEmptyFormulas(shape.TextXForm.TxtHeight);
        }
        /// <summary>
        /// Create shape's Connections by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        public static void CreateShapeConnectionsF(Shape shape, VariablesKeeper variables)
        {
          if (shape.MasterShape== null || shape.MasterShape.Connections==null || shape.MasterShape.Connections.Count == 0)
          {
            return;
          }
          foreach (Connection masterConnection in shape.MasterShape.Connections)
            {
                Connection shapeConnection = CreateConnection(masterConnection, variables);
                shapeConnection.IX = shape.Connections.Add(shapeConnection);
            }
        }

        private static Connection CreateConnection(Connection masterConnection,
            VariablesKeeper variables)
        {
            Connection shapeConnection = new Connection();
            FormulasParser parser = new FormulasParser(variables);
            shapeConnection.DirX.Value = masterConnection.DirX.Value;
            shapeConnection.DirY.Value = masterConnection.DirY.Value;
            shapeConnection.ID = masterConnection.ID;
            shapeConnection.Name = masterConnection.Name;
            shapeConnection.NameU = masterConnection.NameU;
            shapeConnection.X.Value = parser.Parse(
                        masterConnection.X.Ufe,
                        masterConnection.X.Value);
            shapeConnection.Y.Value = parser.Parse(
                        masterConnection.Y.Ufe,
                        masterConnection.Y.Value);

            FormulasHelper.SetInheritedFormulas(shapeConnection);
            return shapeConnection;
        }


        /// <summary>
        /// Create shape's Geoms by parsing formulas of mastershape.
        /// </summary>
        /// <param name="shape"></param>
        /// <param name="variables"></param>
        /// <param name="isRecalculate"></param>
        public static void CreateShapeGeomsF(Shape shape, VariablesKeeper variables ,bool isRecalculate)
        {
          if (shape.MasterShape ==null || shape.MasterShape.Geoms==null ||shape.MasterShape.Geoms.Count == 0
                ||(shape.Geoms!= null && shape.Geoms.Count == shape.MasterShape.Geoms.Count))
          {
            return;
          }
          foreach (Geom masterGeom in shape.MasterShape.Geoms)
          {
              if (masterGeom.HasFormula())
              {
                  Geom shapeGeom = CreateGeom(shape, masterGeom, variables, isRecalculate);
              }
              else
              {
                    Geom shapeGeom = CreateGeom(shape, masterGeom, variables, false);
              }
          }
        }

        public static bool HasMasterFormula(Shape shape)
        {
            foreach (Geom masterGeom in shape.MasterShape.Geoms)
            {
                if (masterGeom.HasFormula())
                {
                    return true;
                }
            }
            return false;
        }

        private static Geom CreateGeom(Shape shape, Geom masterGeom, VariablesKeeper variables,bool isRecalculate)
        {
            Geom shapeGeom = new Geom();
            FormulasParser parser = new FormulasParser(variables);
            shapeGeom.NoFill.Value = masterGeom.NoFill.Value;
            shapeGeom.NoLine.Value = masterGeom.NoLine.Value;
            shapeGeom.NoShow.Value = masterGeom.NoShow.Value;
            shapeGeom.NoSnap.Value = masterGeom.NoSnap.Value;
            if (isRecalculate)
            {
                if (masterGeom.NoFill.Ufe.F.Length > 0 && masterGeom.NoFill.Ufe.F != BinConst.Inh && masterGeom.NoFill.Ufe.F != FormulaConst.NoFormula)
                {
                    double noFill = parser.Parse(masterGeom.NoFill.Ufe, masterGeom.NoFill.Value == BOOL.True ? 1 : 0);
                    shapeGeom.NoFill.Value = noFill == 1 ? BOOL.True : BOOL.False;
                    if (shapeGeom.NoFill.Value != masterGeom.NoFill.Value)
                    {
                        FormulasHelper.SetInheritedFormulas(shapeGeom.NoFill);
                    }
                }
     
                if (masterGeom.NoLine.Ufe.F.Length > 0 && masterGeom.NoLine.Ufe.F != BinConst.Inh && masterGeom.NoLine.Ufe.F != FormulaConst.NoFormula)
                {
                    double noLine = parser.Parse(masterGeom.NoLine.Ufe, masterGeom.NoLine.Value == BOOL.True ? 1 : 0);
                    shapeGeom.NoLine.Value = noLine == 1 ? BOOL.True : BOOL.False;
                    if (shapeGeom.NoLine.Value != masterGeom.NoLine.Value)
                    {
                        FormulasHelper.SetInheritedFormulas(shapeGeom.NoLine);
                    }
                }
 
                if (masterGeom.NoShow.Ufe.F.Length > 0 && masterGeom.NoShow.Ufe.F != BinConst.Inh && masterGeom.NoShow.Ufe.F != FormulaConst.NoFormula)
                {
                    double noShow = parser.Parse(masterGeom.NoShow.Ufe, masterGeom.NoShow.Value == BOOL.True ? 1 : 0);
                    shapeGeom.NoShow.Value = noShow == 1 ? BOOL.True : BOOL.False;
                    if (shapeGeom.NoShow.Value != masterGeom.NoShow.Value)
                    {
                        FormulasHelper.SetInheritedFormulas(shapeGeom.NoShow);
                    }
                }

                if (masterGeom.NoSnap.Ufe.F.Length > 0 && masterGeom.NoSnap.Ufe.F != BinConst.Inh && masterGeom.NoSnap.Ufe.F !=FormulaConst.NoFormula)
                {
                    double noSnap = parser.Parse(masterGeom.NoSnap.Ufe, masterGeom.NoSnap.Value == BOOL.True ? 1 : 0);
                    shapeGeom.NoSnap.Value = noSnap == 1 ? BOOL.True : BOOL.False;
                    if (shapeGeom.NoSnap.Value != masterGeom.NoSnap.Value)
                    {
                        FormulasHelper.SetInheritedFormulas(shapeGeom.NoSnap);
                    }
                }
            }

            //need to add geom in collection before working with coordinates
            //because in process working with coordinates in list of variables 
            //new values are added permanently
            shapeGeom.IX = shape.Geoms.Add(shapeGeom);


            foreach (Coordinate masterCoord in masterGeom.CoordinateCol)
            {
                Coordinate newCoord = null;
                variables.AddShapeRecords(shape);
                if (masterCoord is MoveTo)
                {
                    newCoord = new MoveTo();
                    CalculateCoordinateValues(parser, (MoveTo)newCoord, (MoveTo)masterCoord);

                    ((MoveTo)newCoord).X.Ufe.F = ((MoveTo)masterCoord).X.Ufe.F;
                    ((MoveTo)newCoord).Y.Ufe.F = ((MoveTo)masterCoord).Y.Ufe.F;
                    newCoord.IX = shapeGeom.CoordinateCol.Add((MoveTo)newCoord) + 1;
 
                }
                else if (masterCoord is LineTo)
                {
                    newCoord = new LineTo();
                    CalculateCoordinateValues(parser, (LineTo)newCoord, (LineTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((LineTo)newCoord) + 1;
                    ((LineTo)newCoord).X.Ufe.F = ((LineTo)masterCoord).X.Ufe.F;
                    ((LineTo)newCoord).Y.Ufe.F = ((LineTo)masterCoord).Y.Ufe.F;
                    if (((LineTo)masterCoord).X.Ufe.IsDefault || ((LineTo)masterCoord).X.Ufe.F.Length == 0)//java 50579
                    {
                        if (shape.MasterShape != null)
                        {
                            if (shape.MasterShape.XForm.Width.Ufe.F.Length >0 )
                            {
                                int index = shape.MasterShape.XForm.Width.Ufe.F.IndexOf("GUARD");
                                if(index!= -1 && MiscUtils.IsNumber( shape.MasterShape.XForm.Width.Ufe.F.Substring(6,shape.MasterShape.XForm.Width.Ufe.F.Length-7)))
                                {
                                    ((LineTo)newCoord).Y.Value = shape.XForm.Height.Value;
                                }
                            }
                            if(shape.MasterShape.XForm.Height.Ufe.F.Length >0 )
                            {
                                int index = shape.MasterShape.XForm.Height.Ufe.F.IndexOf("GUARD");
                                if(index!= -1 && MiscUtils.IsNumber( shape.MasterShape.XForm.Height.Ufe.F.Substring(6,shape.MasterShape.XForm.Height.Ufe.F.Length-7)))
                                {
                                    ((LineTo)newCoord).X.Value = shape.XForm.Width.Value;
                                }
                            }
                        }
                    }
                }
                else if (masterCoord is EllipticalArcTo)
                {
                    newCoord = new EllipticalArcTo();
                    CalculateCoordinateValues(parser, (EllipticalArcTo)newCoord, (EllipticalArcTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((EllipticalArcTo)newCoord) + 1;

                    ((EllipticalArcTo)newCoord).X.Ufe.F = ((EllipticalArcTo)masterCoord).X.Ufe.F;
                    ((EllipticalArcTo)newCoord).Y.Ufe.F = ((EllipticalArcTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is ArcTo)
                {
                    newCoord = new ArcTo();
                    CalculateCoordinateValues(parser, (ArcTo)newCoord, (ArcTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((ArcTo)newCoord) + 1;

                    ((ArcTo)newCoord).X.Ufe.F = ((ArcTo)masterCoord).X.Ufe.F;
                    ((ArcTo)newCoord).Y.Ufe.F = ((ArcTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is SplineStart)
                {
                    newCoord = new SplineStart();
                    CalculateCoordinateValues(parser, (SplineStart)newCoord, (SplineStart)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((SplineStart)newCoord) + 1;


                    ((SplineStart)newCoord).X.Ufe.F = ((SplineStart)masterCoord).X.Ufe.F;
                    ((SplineStart)newCoord).Y.Ufe.F = ((SplineStart)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is SplineKnot)
                {
                    newCoord = new SplineKnot();
                    CalculateCoordinateValues(parser, (SplineKnot)newCoord, (SplineKnot)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((SplineKnot)newCoord) + 1;


                    ((SplineKnot)newCoord).X.Ufe.F = ((SplineKnot)masterCoord).X.Ufe.F;
                    ((SplineKnot)newCoord).Y.Ufe.F = ((SplineKnot)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is Ellipse)
                {
                    newCoord = new Ellipse();
                    CalculateCoordinateValues(parser, (Ellipse)newCoord, (Ellipse)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((Ellipse)newCoord) + 1;


                    ((Ellipse)newCoord).X.Ufe.F = ((Ellipse)masterCoord).X.Ufe.F;
                    ((Ellipse)newCoord).Y.Ufe.F = ((Ellipse)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is PolylineTo)
                {
                    newCoord = new PolylineTo();
                    CalculateCoordinateValues(parser, (PolylineTo)newCoord, (PolylineTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((PolylineTo)newCoord) + 1;


                    ((PolylineTo)newCoord).X.Ufe.F = ((PolylineTo)masterCoord).X.Ufe.F;
                    ((PolylineTo)newCoord).Y.Ufe.F = ((PolylineTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is RelMoveTo)
                {
                    newCoord = new RelMoveTo();
                    CalculateCoordinateValues(parser, (RelMoveTo)newCoord, (RelMoveTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((RelMoveTo)newCoord) + 1;


                    ((RelMoveTo)newCoord).X.Ufe.F = ((RelMoveTo)masterCoord).X.Ufe.F;
                    ((RelMoveTo)newCoord).Y.Ufe.F = ((RelMoveTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is RelLineTo)
                {
                    newCoord = new RelLineTo();
                    CalculateCoordinateValues(parser, (RelLineTo)newCoord, (RelLineTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((RelLineTo)newCoord) + 1;


                    ((RelLineTo)newCoord).X.Ufe.F = ((RelLineTo)masterCoord).X.Ufe.F;
                    ((RelLineTo)newCoord).Y.Ufe.F = ((RelLineTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is RelEllipticalArcTo)
                {
                    newCoord = new RelEllipticalArcTo();
                    CalculateCoordinateValues(parser, (RelEllipticalArcTo)newCoord, (RelEllipticalArcTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((RelEllipticalArcTo)newCoord) + 1;


                    ((RelEllipticalArcTo)newCoord).X.Ufe.F = ((RelEllipticalArcTo)masterCoord).X.Ufe.F;
                    ((RelEllipticalArcTo)newCoord).Y.Ufe.F = ((RelEllipticalArcTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is RelCubBezTo)
                {
                    newCoord = new RelCubBezTo();
                    CalculateCoordinateValues(parser, (RelCubBezTo)newCoord, (RelCubBezTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((RelCubBezTo)newCoord) + 1;


                    ((RelCubBezTo)newCoord).X.Ufe.F = ((RelCubBezTo)masterCoord).X.Ufe.F;
                    ((RelCubBezTo)newCoord).Y.Ufe.F = ((RelCubBezTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is RelQuadBezTo)
                {
                    newCoord = new RelQuadBezTo();
                    CalculateCoordinateValues(parser, (RelQuadBezTo)newCoord, (RelQuadBezTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((RelQuadBezTo)newCoord) + 1;


                    ((RelQuadBezTo)newCoord).X.Ufe.F = ((RelQuadBezTo)masterCoord).X.Ufe.F;
                    ((RelQuadBezTo)newCoord).Y.Ufe.F = ((RelQuadBezTo)masterCoord).Y.Ufe.F;
                }
                else if (masterCoord is NURBSTo)
                {
                    newCoord = new NURBSTo();
                    CalculateCoordinateValues(parser, (NURBSTo)newCoord, (NURBSTo)masterCoord);
                    newCoord.IX = shapeGeom.CoordinateCol.Add((NURBSTo)newCoord) + 1;


                    ((NURBSTo)newCoord).X.Ufe.F = ((NURBSTo)masterCoord).X.Ufe.F;
                    ((NURBSTo)newCoord).Y.Ufe.F = ((NURBSTo)masterCoord).Y.Ufe.F;

                    ((NURBSTo)newCoord).E.Ufe = new UnitFormulaErr(MeasureConst.NURBS, ((NURBSTo)masterCoord).E.Ufe.F, ShareConst.Empty);
                    ((NURBSTo)newCoord).E.Ufe.F = ((NURBSTo)masterCoord).E.Value;
                    ((NURBSTo)newCoord).E.Value = ((NURBSTo)masterCoord).E.Value;
              
                }

                if (newCoord == null)
                {
                    newCoord = (Coordinate)masterCoord.Clone();
                    newCoord.IX = InheriteHelper.AddCoordinateByType(shapeGeom, newCoord) + 1;
                }


            }

            variables.AddShapeRecords(shape);
            RecalculateGeomCoordinatesValues(shape, shapeGeom, variables);

            foreach (Coordinate coord in shapeGeom.CoordinateCol)
            {          
                if (coord is NURBSTo)
                {
                    continue;
                }
                FormulasHelper.SetInheritedFormulas(coord);
            }
            return shapeGeom;
        }

        
        public static void RecalculateGeomConnector(Shape shape, Geom geom)
        {
            MoveTo m = null;
            LineTo l = null;
            foreach (Coordinate coordinate in geom.CoordinateCol)
            {
                if (coordinate is MoveTo)
                {
                    m = (MoveTo)coordinate;
     
                }
                else if (coordinate is LineTo)
                {
                   l = (LineTo)coordinate;
                    if (m != null && l != null)
                    {
                        if (m.X.Value == 0 && m.Y.Value == l.Y.Value)
                        {
                            l.X.Value = shape.XForm.Width.Value;
                        }
                        else if(m.Y.Value == 0 && m.X.Value == l.X.Value)
                        {
                            l.Y.Value = shape.XForm.Height.Value;
                        }
                    }
                }
            }

        }

        public static void RecalculateGeomCoordinatesValues(Shape shape, Geom geom, VariablesKeeper variables)
        {
            FormulasParser parser = new FormulasParser(variables);
            CalculateGeomCell(parser, geom);

            foreach (Coordinate coordinate in geom.CoordinateCol)
            {
                variables.AddShapeRecords(shape);
                if (coordinate is MoveTo)
                    CalculateCoordinateValues(parser, (MoveTo)coordinate, (MoveTo)coordinate);
                else if (coordinate is LineTo)
                    CalculateCoordinateValues(parser, (LineTo)coordinate, (LineTo)coordinate);
                else if (coordinate is EllipticalArcTo)
                    CalculateCoordinateValues(parser, (EllipticalArcTo)coordinate, (EllipticalArcTo)coordinate);
                else if (coordinate is ArcTo)
                    CalculateCoordinateValues(parser, (ArcTo)coordinate, (ArcTo)coordinate);
                else if (coordinate is SplineStart)
                    CalculateCoordinateValues(parser, (SplineStart)coordinate, (SplineStart)coordinate);
                else if (coordinate is SplineKnot)
                    CalculateCoordinateValues(parser, (SplineKnot)coordinate, (SplineKnot)coordinate);
                else if (coordinate is Ellipse)
                    CalculateCoordinateValues(parser, (Ellipse)coordinate, (Ellipse)coordinate);
                else if (coordinate is PolylineTo)
                    CalculateCoordinateValues(parser, (PolylineTo)coordinate, (PolylineTo)coordinate);
                else if (coordinate is RelMoveTo)
                    CalculateCoordinateValues(parser, (RelMoveTo)coordinate, (RelMoveTo)coordinate);
                else if (coordinate is RelLineTo)
                    CalculateCoordinateValues(parser, (RelLineTo)coordinate, (RelLineTo)coordinate);
                else if (coordinate is RelEllipticalArcTo)
                    CalculateCoordinateValues(parser, (RelEllipticalArcTo)coordinate, (RelEllipticalArcTo)coordinate);
                else if (coordinate is RelCubBezTo)
                    CalculateCoordinateValues(parser, (RelCubBezTo)coordinate, (RelCubBezTo)coordinate);
                else if (coordinate is RelQuadBezTo)
                    CalculateCoordinateValues(parser, (RelQuadBezTo)coordinate, (RelQuadBezTo)coordinate);

                variables.Update();
            }
        }
        public static float[] CalculateMinMaxXY(Geom geom)
        {
            float[] result = new float[4];
            if (geom.CoordinateCol.LineToCol.Count > 1)
            {
                foreach (LineTo lt in geom.CoordinateCol.LineToCol)
                {
                    if (lt.X.Value > result[0])
                        result[0] = (float)lt.X.Value;
                    if (lt.X.Value < result[1])
                        result[1] = (float)lt.X.Value;

                    if (lt.Y.Value > result[2])
                        result[2] = (float)lt.Y.Value;
                    if (lt.Y.Value < result[3])
                        result[3] = (float)lt.Y.Value;
                }
            }
            return result;
        }
        public static PointF[] CalculateMaxCell(Geom geom)
        {
            PointF[] result = new PointF[2];
            if (geom.CoordinateCol.LineToCol.Count > 1)
            {
                foreach (LineTo lt in geom.CoordinateCol.LineToCol)
                {
                    if (lt.X.Value < 0)
                    {
                        if (Math.Abs(lt.X.Value) > Math.Abs(result[0].X))
                            result[0].X = (float)lt.X.Value;
                    }
                    else
                    {
                        if (Math.Abs(lt.X.Value) > Math.Abs(result[1].X))
                            result[1].X = (float)lt.X.Value;
                    }
                    if (lt.Y.Value < 0)
                    {
                        if (Math.Abs(lt.Y.Value) > Math.Abs(result[0].Y))
                            result[0].Y = (float)lt.Y.Value;
                    }
                    else
                    {
                        if (Math.Abs(lt.Y.Value) > Math.Abs(result[1].Y))
                            result[1].Y = (float)lt.Y.Value;
                    }
                }
            }
            return result;

        }

        #region Calculating coordinate values

        private static void CalculateGeomCell(FormulasParser parser,Geom geom)
        {
            geom.NoFill.Value = parser.Parse(geom.NoFill.Ufe, geom.NoFill.Value == BOOL.True ? 1 : 0) == 1 ? BOOL.True : BOOL.False;
            geom.NoLine.Value = parser.Parse(geom.NoLine.Ufe, geom.NoLine.Value == BOOL.True ? 1 : 0) == 1 ? BOOL.True : BOOL.False;
            geom.NoShow.Value = parser.Parse(geom.NoShow.Ufe, geom.NoShow.Value == BOOL.True ? 1:0) == 1?BOOL.True:BOOL.False;

        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            MoveTo coord, MoveTo masterCoord)
        {
          if (masterCoord == null)
          {
            masterCoord = coord;
          }
          coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
        }

        

        public static void CalculateCoordinateValues(FormulasParser parser,
            LineTo coord, LineTo masterCoord)
        {
          if (masterCoord == null)
          {
            masterCoord = coord;
          }
          coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
        }

        

        private static void CalculateCoordinateValues(FormulasParser parser,
            EllipticalArcTo coord, EllipticalArcTo masterCoord)
        {
          if (masterCoord == null)
          {
            masterCoord = coord;
          }
          coord.X.Value = parser.Parse(masterCoord.X.Ufe,masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe,masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe,masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe,masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe,masterCoord.C.Value);
            coord.D.Value = parser.Parse(masterCoord.D.Ufe,masterCoord.D.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            ArcTo coord, ArcTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            SplineStart coord, SplineStart masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe, masterCoord.C.Value);

            coord.D.Value = masterCoord.D.Value;
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            SplineKnot coord, SplineKnot masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            Ellipse coord, Ellipse masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe, masterCoord.C.Value);
            coord.D.Value = parser.Parse(masterCoord.D.Ufe, masterCoord.D.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            PolylineTo coord, PolylineTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = masterCoord.A.Value;
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            RelMoveTo coord, RelMoveTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            RelLineTo coord, RelLineTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            RelEllipticalArcTo coord, RelEllipticalArcTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe, masterCoord.C.Value);
            coord.D.Value = parser.Parse(masterCoord.D.Ufe, masterCoord.D.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            RelCubBezTo coord, RelCubBezTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe, masterCoord.C.Value);
            coord.D.Value = parser.Parse(masterCoord.D.Ufe, masterCoord.D.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
            RelQuadBezTo coord, RelQuadBezTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
        }

        private static void CalculateCoordinateValues(FormulasParser parser,
    NURBSTo coord, NURBSTo masterCoord)
        {
            if (masterCoord == null)
            {
                masterCoord = coord;
            }
            coord.X.Value = parser.Parse(masterCoord.X.Ufe, masterCoord.X.Value);
            coord.Y.Value = parser.Parse(masterCoord.Y.Ufe, masterCoord.Y.Value);
            coord.A.Value = parser.Parse(masterCoord.A.Ufe, masterCoord.A.Value);
            coord.B.Value = parser.Parse(masterCoord.B.Ufe, masterCoord.B.Value);
            coord.C.Value = parser.Parse(masterCoord.C.Ufe, masterCoord.C.Value);
            coord.D.Value = parser.Parse(masterCoord.D.Ufe, masterCoord.D.Value);
            
        }
        #endregion Calculating coordinate values

    }
}
