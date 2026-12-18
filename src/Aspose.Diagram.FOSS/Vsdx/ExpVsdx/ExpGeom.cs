namespace Aspose.Diagram.OpenXML
{
    class ExpGeom
    {
        private Geom m_geom;
        private Geom m_mastergeom;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpGeom(Geom geom, XmlTextWriter writer, Geom mastergeom)
        {
            m_geom = geom;
            m_mastergeom = mastergeom;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(m_writer);
        }
        internal void Write()
        {
            WriteCoordinate();
        }


        #region WriteGeom
       
        internal void WriteCoordinate()
        {
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.GeomConst.GeomVsdx);
            m_writer.WriteAttribute(DGConst.IX, m_geom.IX);
            m_writer.WriteBoolAttribute(DGConst.Del,m_geom.Del);
            if (m_mastergeom == null 
                || (m_mastergeom.NoFill.Value != m_geom.NoFill.Value))
            {
                WriteNoFill();
            }
            if (m_mastergeom == null
             || (m_mastergeom.NoLine.Value != m_geom.NoLine.Value))
            {
                WriteNoLine();
            }
            if (m_mastergeom == null
             || (m_mastergeom.NoQuickDrag.Value != m_geom.NoQuickDrag.Value))
            {
                WriteNoQuickDrag();
            }
            if (m_mastergeom == null
            || (m_mastergeom.NoShow.Value != m_geom.NoShow.Value))
            {
                WriteNoShow();
            }
            if (m_mastergeom == null
          || (m_mastergeom.NoSnap.Value != m_geom.NoSnap.Value))
            {
                WriteNoSnap();
            }
            foreach (Coordinate coordinate in m_geom.CoordinateCol)
            {
                if (coordinate is MoveTo)
                {
                    WriteMoveTo(coordinate);
                }
                else if(coordinate is RelMoveTo)
                {
                    WriteRelMoveTo(coordinate);
                }
                else if (coordinate is LineTo)
                {
                    WriteLineTo(coordinate);
                }
                else if(coordinate is RelLineTo)
                {
                    WriteRelLineTo(coordinate);
                }
                else if(coordinate is ArcTo)
                {
                    WriteArcTo(coordinate);
                }
                else if(coordinate is InfiniteLine)
                {
                    WriteInfiniteLine(coordinate);
                }
                else if(coordinate is Ellipse)
                {
                    WriteEllipse(coordinate);
                }
                else if(coordinate is EllipticalArcTo)
                {
                    WriteEllipticalArcTo(coordinate);
                }
                else if(coordinate is RelEllipticalArcTo)
                {
                    WriteRelEllipticalArcTo(coordinate);
                }
                else if(coordinate is SplineStart)
                {
                    WriteSplineStart(coordinate);
                }
                else if(coordinate is SplineKnot)
                {
                    WriteSplineKnot(coordinate);
                }
                else if(coordinate is PolylineTo)
                {
                    WritePolylineTo(coordinate);
                }
                else if(coordinate is NURBSTo)
                {
                   
                    WriteNURBSTo(coordinate);
                }
                else if(coordinate is RelCubBezTo)
                {
                    WriteRelCubBezTo(coordinate);
                }
                else if(coordinate is RelQuadBezTo)
                {
                    WriteRelQuadBezTo(coordinate);
                }
                              
            }

            m_writer.WriteEndElement();
        }


        internal void WriteNoFill()
        {
            m_writer.SaveValue(DGConst.GeomConst.NoFill, m_geom.NoFill);
        }
        internal void WriteNoQuickDrag()
        {
            m_writer.SaveValue(DGConst.GeomConst.NoQuickDrag, m_geom.NoQuickDrag);
        }

        internal void WriteNoLine()
        {
            m_writer.SaveValue(DGConst.GeomConst.NoLine, m_geom.NoLine);
        }


        internal void WriteNoShow()
        {
            m_writer.SaveValue(DGConst.GeomConst.NoShow, m_geom.NoShow);
        }

        internal void WriteNoSnap()
        {
            m_writer.SaveValue(DGConst.GeomConst.NoSnap, m_geom.NoSnap);
        }


        public void WriteMoveTo(Coordinate coordinate)
        {
            new ExpMoveTo((MoveTo)coordinate, m_writer).Write();
        }
        public void WriteRelMoveTo(Coordinate coordinate)
        {
            new ExpRelMoveTo((RelMoveTo)coordinate, m_writer).Write();
        }
        public void WriteLineTo(Coordinate coordinate)
        {
            new ExpLineTo((LineTo)coordinate, m_writer).Write();
        }
        public void WriteRelLineTo(Coordinate coordinate)
        {
            new ExpRelLineTo((RelLineTo)coordinate, m_writer).Write();
        }
        public void WriteArcTo(Coordinate coordinate)
        {
            new ExpArcTo((ArcTo)coordinate, m_writer).Write();
        }
        public void WriteInfiniteLine(Coordinate coordinate)
        {
            new ExpInfiniteLine((InfiniteLine)coordinate, m_writer).Write();
        }
        public void WritePolylineTo(Coordinate coordinate)
        {
            new ExpPolylineTo((PolylineTo)coordinate, m_writer).Write();
        }
        public void WriteEllipse(Coordinate coordinate)
        {
            new ExpEllipse((Ellipse)coordinate, m_writer).Write();
        }
        public void WriteEllipticalArcTo(Coordinate coordinate)
        {
            new ExpEllipticalArcTo((EllipticalArcTo)coordinate, m_writer).Write();
        }
        public void WriteRelEllipticalArcTo(Coordinate coordinate)
        {
            new ExpRelEllipticalArcTo((RelEllipticalArcTo)coordinate, m_writer).Write();
        }
        public void WriteSplineStart(Coordinate coordinate)
        {
            new ExpSplineStart((SplineStart)coordinate, m_writer).Write();
        }
        public void WriteSplineKnot(Coordinate coordinate)
        {
            new ExpSplineKnot((SplineKnot)coordinate, m_writer).Write();
        }
        public void WriteNURBSTo(Coordinate coordinate)
        {
            new ExpNURBSTo((NURBSTo)coordinate, m_writer).Write();
        }
        public void WriteRelCubBezTo(Coordinate coordinate)
        {
            new ExpRelCubBezTo((RelCubBezTo)coordinate, m_writer).Write();
        }
        public void WriteRelQuadBezTo(Coordinate coordinate)
        {
            new ExpRelQuadBezTo((RelQuadBezTo)coordinate, m_writer).Write();
        }
        #endregion
    }
}
