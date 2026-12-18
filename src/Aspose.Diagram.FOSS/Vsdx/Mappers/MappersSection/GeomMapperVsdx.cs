namespace Aspose.Diagram
{
    //internal delegate void SaveCoordinateDelegate(Coordinate element);
	/// <summary>
	/// Mapper for Geom class (Vsdx).
	/// </summary>
    internal class GeomMapperVsdx : VsdxMapperSection
	{

		#region Private fields
		private Geom m_Geom;
		#endregion

		#region Public Constructors 
		public GeomMapperVsdx(Geom geom, VsdxXmlHelper xmlHelper)
		: base(geom.Node, xmlHelper)
		{
			m_Geom = geom;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewCoordinate();
                        break;
                    case DGConst.GeomConst.NoFill:
                        LoadNoFill();
                        break;
                    case DGConst.GeomConst.NoLine:
                        LoadNoLine();
                        break;
                    case DGConst.GeomConst.NoShow:
                        LoadNoShow();
                        break;
                    case DGConst.GeomConst.NoSnap:
                        LoadNoSnap();
                        break;
                    case DGConst.GeomConst.NoQuickDrag:
                        LoadNoQuickDrag();
                        break;
                 }

            }
        }
		
		protected override void ReadAttributes()
		{
            m_Geom.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_Geom.IX);
            m_Geom.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Geom.Del);

		}

       

		#endregion

		#region Private methods

        #region Load
        public void LoadNoFill()
		{
			LoadValue(m_Geom.NoFill);
		}

		public void LoadNoLine()
		{
			LoadValue(m_Geom.NoLine);
		}

		public void LoadNoShow()
		{
			LoadValue(m_Geom.NoShow);
		}

		public void LoadNoSnap()
		{
			LoadValue(m_Geom.NoSnap);
		}

        public void LoadNoQuickDrag()
        {
            LoadValue(m_Geom.NoQuickDrag);
        }

        public void NewCoordinate()
        {
            string coordType = XmlHelperR.ReadAttribute(VsdxConst.T, string.Empty);
            if (coordType.Length == 0)
                Except.DiagramException(Resource.GetString("elemerr", m_Geom.Node.Path));
            this.CreateCoordinateByType(coordType);
        }

        private void CreateCoordinateByType(string coordType)
        {
            switch (coordType)
            {
                case DGConst.GeomConst.MoveTo:
                    LoadMoveTo();
                    break;
                case DGConst.GeomConst.RelMoveTo:
                    LoadRelMoveTo();
                    break;
                case DGConst.GeomConst.LineTo:
                    LoadLineTo();
                    break;
                case DGConst.GeomConst.RelLineTo:
                    LoadRelLineTo();
                    break;
                case DGConst.GeomConst.ArcTo:
                    LoadArcTo();
                    break;
                case DGConst.GeomConst.InfiniteLine:
                    LoadInfiniteLine();
                    break;
                case DGConst.GeomConst.Ellipse:
                    LoadEllipse();
                    break;
                case DGConst.GeomConst.EllipticalArcTo:
                    LoadEllipticalArcTo();
                    break;
                case DGConst.GeomConst.RelEllipticalArcTo:
                    LoadRelEllipticalArcTo();
                    break;
                case DGConst.GeomConst.SplineStart:
                    LoadSplineStart();
                    break;
                case DGConst.GeomConst.SplineKnot:
                    LoadSplineKnot();
                    break;
                case DGConst.GeomConst.PolylineTo:
                    LoadPolylineTo();
                    break;
                case DGConst.GeomConst.NURBSTo:
                    LoadNURBSTo();
                    break;
                case DGConst.GeomConst.RelCubBezTo:
                    LoadRelCubBezTo();
                    break;
                case DGConst.GeomConst.RelQuadBezTo:
                    LoadRelQuadBezTo();
                    break;
                default:
                    Except.DiagramException(Resource.GetString("unknowncoordinatetypeerr", coordType));
                    break;
            }
        }

        public void LoadRelQuadBezTo()
        {
            RelQuadBezTo relQuadBezTo = new RelQuadBezTo(m_Geom.Node);
            new RelQuadBezToMapperVsdx(relQuadBezTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(relQuadBezTo);
        }

        public void LoadRelEllipticalArcTo()
        {
            RelEllipticalArcTo ellipticalArcTo = new RelEllipticalArcTo(m_Geom.Node);
            new RelEllipticalArcToMapperVsdx(ellipticalArcTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(ellipticalArcTo);
        }

        public void LoadRelLineTo()
        {
            RelLineTo lineTo = new RelLineTo(m_Geom.Node);
            new RelLineToMapperVsdx(lineTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(lineTo);
        }

        public void LoadRelMoveTo()
        {
            RelMoveTo moveTo = new RelMoveTo(m_Geom.Node);
            new RelMoveToMapperVsdx(moveTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(moveTo);
        }

        public void LoadRelCubBezTo()
        {
            RelCubBezTo relCubBezTo = new RelCubBezTo(m_Geom.Node);
            new RelCubBezToMapperVsdx(relCubBezTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(relCubBezTo);
        }

        public void LoadMoveTo()
        {
            MoveTo moveTo = new MoveTo(m_Geom.Node);
            new MoveToMapperVsdx(moveTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(moveTo);
        }
        public void LoadLineTo()
        {
            LineTo lineTo = new LineTo(m_Geom.Node);
            new LineToMapperVsdx(lineTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(lineTo);
        }
        public void LoadArcTo()
        {
            ArcTo arcTo = new ArcTo(m_Geom.Node);
            new ArcToMapperVsdx(arcTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(arcTo);
        }
        public void LoadInfiniteLine()
        {
            InfiniteLine infiniteLine = new InfiniteLine(m_Geom.Node);
            new InfiniteLineMapperVsdx(infiniteLine, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(infiniteLine);
        }
        public void LoadEllipse()
        {
            Ellipse ellipse = new Ellipse(m_Geom.Node);
            new EllipseMapperVsdx(ellipse, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(ellipse);
        }
        public void LoadEllipticalArcTo()
        {
            EllipticalArcTo ellipticalArcTo = new EllipticalArcTo(m_Geom.Node);
            new EllipticalArcToMapperVsdx(ellipticalArcTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(ellipticalArcTo);
        }
        public void LoadSplineStart()
        {
            SplineStart splineStart = new SplineStart(m_Geom.Node);
            new SplineStartMapperVsdx(splineStart, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(splineStart);
        }
        public void LoadSplineKnot()
        {
            SplineKnot splineKnot = new SplineKnot(m_Geom.Node);
            new SplineKnotMapperVsdx(splineKnot, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(splineKnot);
        }
        public void LoadPolylineTo()
        {
            PolylineTo polylineTo = new PolylineTo(m_Geom.Node);
            new PolylineToMapperVsdx(polylineTo, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(polylineTo);
        }
        public void LoadNURBSTo()
        {
            NURBSTo nurbsto = new NURBSTo(m_Geom.Node);
            new NURBSToMapperVsdx(nurbsto, XmlHelperR).Load();
            m_Geom.CoordinateCol.Add(nurbsto);
        }

		#endregion


        #endregion

    }
}
