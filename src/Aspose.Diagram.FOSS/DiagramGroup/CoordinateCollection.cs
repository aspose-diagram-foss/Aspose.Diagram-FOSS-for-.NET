namespace Aspose.Diagram
{
	/// <summary>
	/// Coordinate collection. 
	/// </summary>
    public class CoordinateCollection : Collection<Coordinate>
	{
		#region Private fields

	    private Node m_parent;
        private MoveToCollection m_MoveToCol;
        private LineToCollection m_LineToCol;
        private ArcToCollection m_ArcToCol;
        private InfiniteLineCollection m_InfiniteLineCol;
        private EllipseCollection m_EllipseCol;
        private EllipticalArcToCollection m_EllipticalArcToCol;
        private SplineStartCollection m_SplineStartCol;
        private SplineKnotCollection m_SplineKnotCol;
        private PolylineToCollection m_PolylineToCol;
        private NURBSToCollection m_NURBSToCol;

        private RelMoveToCollection m_RelMoveToCol;
        private RelLineToCollection m_RelLineToCol;
        private RelEllipticalArcToCollection m_RelEllipticalArcToCol;
        private RelCubBezToCollection m_RelCubBezToCol;
        private RelQuadBezToCollection m_RelQuadBezToCol;
		#endregion

		#region Public Constructors 
        internal CoordinateCollection(Node parent)
        {
            m_parent = parent;
            Init();
        }
		#endregion

		#region Public methods
		


        /// <summary>
        /// Contains the x- and y-coordinates of the first vertex of a shape, or contains the x- and y-coordinates of the first vertex after a break in a path.
        /// </summary>
        public MoveToCollection MoveToCol
        {
            get { return m_MoveToCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates of the ending vertex of a straight line segment. These coordinates are contained in the X and Y elements, respectively.
        /// </summary>
        public LineToCollection LineToCol
        {
            get { return m_LineToCol; }
        }
        /// <summary>
        /// Contains the x- and y-coordinates and bow of a circular arc represented respectively by the X, Y, and A elements.
        /// </summary>
        public ArcToCollection ArcToCol
        {
            get { return m_ArcToCol; }
        }
        /// <summary>
        /// Contains elements specifying the x- and y-coordinates of two points on an infinite line. The X and Y elements specify the x- and y-coordinates of the first point, and the A and B elements specify the x- and y-coordinates of the second point.
        /// </summary>
        public InfiniteLineCollection InfiniteLineCol
        {
            get { return m_InfiniteLineCol; }
        }
        /// <summary>
        /// Contains elements specifying the x- and y-coordinates of the ellipse's center point and two points on the ellipse.
        /// </summary>
        public EllipseCollection EllipseCol
        {
            get { return m_EllipseCol; }
        }
        /// <summary>
        /// Contains elements that specify information about an elliptical arc.
        /// </summary>
        public EllipticalArcToCollection EllipticalArcToCol
        {
            get { return m_EllipticalArcToCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates for a spline's second control point, its second knot, its first knot, the last knot, and the degree of the spline. This information is contained in the X, Y, A, B, C, and D elements, respectively.
        /// </summary>
        public SplineStartCollection SplineStartCol
        {
            get { return m_SplineStartCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates for a spline's control point and a spline's knot, represented by the X, Y, and A elements, respectively.
        /// </summary>
        public SplineKnotCollection SplineKnotCol
        {
            get { return m_SplineKnotCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates of the last point of a polyline and a polyline formula. The coordinates are specified in the X and Y elements, and the formula is specified in the A element.
        /// </summary>
        public PolylineToCollection PolylineToCol
        {
            get { return m_PolylineToCol; }
        }
        /// <summary>
        /// Contains the x- and y-coordinates, position of the second to last knot, position of the last weight, position of the first knot, position of the first weight, and the formula for a nonuniform rational B-spline (NURBS). This information is specified in the X, Y, A, B, C, D, and E elements, respectively.
        /// </summary>
        public NURBSToCollection NURBSToCol
        {
            get { return m_NURBSToCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates for a RelCubBezTo's points.Coordinates are specified as relative coordinates.
        /// </summary>
        public RelCubBezToCollection RelCubBezToCol
        {
            get { return m_RelCubBezToCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates for a RelQuadBezTo's points.Coordinates are specified as relative coordinates.
        /// </summary>
        public RelQuadBezToCollection RelQuadBezToCol
        {
            get { return m_RelQuadBezToCol; }
        }
        /// <summary>
        /// Contains the x- and y-coordinates of the first vertex of a shape, or contains the x- and y-coordinates of the first vertex after a break in a path.Coordinates are specified as relative coordinates.
        /// </summary>
        public RelMoveToCollection RelMoveToCol
        {
            get { return m_RelMoveToCol; }
        }
        /// <summary>
        /// Contains x- and y-coordinates of the ending vertex of a straight line segment. These coordinates are contained in the X and Y elements, respectively.Coordinates are specified as relative coordinates.
        /// </summary>
        public RelLineToCollection RelLineToCol
        {
            get { return m_RelLineToCol; }
        }
        /// <summary>
        /// Contains elements that specify information about an elliptical arc.Coordinates are specified as relative coordinates.
        /// </summary>
        public RelEllipticalArcToCollection RelEllipticalArcToCol
        {
            get { return m_RelEllipticalArcToCol; }
        }
        

        #region Add Remove

        /// <summary>
        /// Add the Coordinate object in the collection.
        /// </summary>
        public new int Add(Coordinate item)
        {
            if(item is MoveTo)
            {
                m_MoveToCol.Add(item as MoveTo);
            }
            else if (item is LineTo)
            {
                m_LineToCol.Add(item as LineTo);
            }
            else if (item is ArcTo)
            {
                m_ArcToCol.Add(item as ArcTo);
            }
            else if (item is InfiniteLine)
            {
                m_InfiniteLineCol.Add(item as InfiniteLine);
            }
            else if (item is Ellipse)
            {
                m_EllipseCol.Add(item as Ellipse);
            }
            else if (item is EllipticalArcTo)
            {
                m_EllipticalArcToCol.Add(item as EllipticalArcTo);
            }
            else if (item is SplineStart)
            {
                m_SplineStartCol.Add(item as SplineStart);
            }
            else if (item is SplineKnot)
            {
                m_SplineKnotCol.Add(item as SplineKnot);
            }
            else if (item is PolylineTo)
            {
                m_PolylineToCol.Add(item as PolylineTo);
            }
            else if (item is NURBSTo)
            {
                m_NURBSToCol.Add(item as NURBSTo);
            }
            else if (item is RelCubBezTo)
            {
                m_RelCubBezToCol.Add(item as RelCubBezTo);
            }
            else if (item is RelQuadBezTo)
            {
                m_RelQuadBezToCol.Add(item as RelQuadBezTo);
            }
            else if (item is RelMoveTo)
            {
                m_RelMoveToCol.Add(item as RelMoveTo);
            }
            else if (item is RelLineTo)
            {
                m_RelLineToCol.Add(item as RelLineTo);
            }
            else if (item is RelEllipticalArcTo)
            {
                m_RelEllipticalArcToCol.Add(item as RelEllipticalArcTo);
            }
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Coordinate object from the collection.
        /// </summary>
        public void Remove(Coordinate item)
        {
            if (item is MoveTo)
            {
                m_MoveToCol.Remove(item as MoveTo);
            }
            else if (item is LineTo)
            {
                m_LineToCol.Remove(item as LineTo);
            }
            else if (item is ArcTo)
            {
                m_ArcToCol.Remove(item as ArcTo);
            }
            else if (item is InfiniteLine)
            {
                m_InfiniteLineCol.Remove(item as InfiniteLine);
            }
            else if (item is Ellipse)
            {
                m_EllipseCol.Remove(item as Ellipse);
            }
            else if (item is EllipticalArcTo)
            {
                m_EllipticalArcToCol.Remove(item as EllipticalArcTo);
            }
            else if (item is SplineStart)
            {
                m_SplineStartCol.Remove(item as SplineStart);
            }
            else if (item is SplineKnot)
            {
                m_SplineKnotCol.Remove(item as SplineKnot);
            }
            else if (item is PolylineTo)
            {
                m_PolylineToCol.Remove(item as PolylineTo);
            }
            else if (item is NURBSTo)
            {
                m_NURBSToCol.Remove(item as NURBSTo);
            }
            else if (item is RelCubBezTo)
            {
                m_RelCubBezToCol.Remove(item as RelCubBezTo);
            }
            else if (item is RelQuadBezTo)
            {
                m_RelQuadBezToCol.Remove(item as RelQuadBezTo);
            }
            else if (item is RelMoveTo)
            {
                m_RelMoveToCol.Remove(item as RelMoveTo);
            }
            else if (item is RelLineTo)
            {
                m_RelLineToCol.Remove(item as RelLineTo);
            }
            else if (item is RelEllipticalArcTo)
            {
                m_RelEllipticalArcToCol.Remove(item as RelEllipticalArcTo);
            }
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the MoveTo object in the collection.
        /// </summary>
        /// <moveTom name="moveTo"></moveTom>
        /// <returns></returns>
        public int Add(MoveTo item)
        {
            m_MoveToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        
        /// <summary>
        /// Remove the MoveTo object from the collection.
        /// </summary>
        /// <moveTom name="moveTo"></moveTom>
        public void Remove(MoveTo item)
        {
            m_MoveToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the LineTo object in the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        /// <returns></returns>
        public int Add(LineTo item)
        {
            m_LineToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }
        /// <summary>
        /// Add the LineTo object in the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        /// <returns></returns>
        internal void Insert(int index,LineTo item)
        {
            m_LineToCol.Add(item);
            item.Node.Parent = m_parent;
            InnerList.Insert(index,item);
        }
        /// <summary>
        /// Remove the LineTo object from the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        public void Remove(LineTo item)
        {
            m_LineToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the ArcTo object in the collection.
        /// </summary>
        /// <arcTom name="arcTo"></arcTom>
        /// <returns></returns>
        public int Add(ArcTo item)
        {
            m_ArcToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the ArcTo object from the collection.
        /// </summary>
        /// <arcTom name="arcTo"></arcTom>
        public void Remove(ArcTo item)
        {
            m_ArcToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the InfiniteLine object in the collection.
        /// </summary>
        /// <infiniteLinem name="infiniteLine"></infiniteLinem>
        /// <returns></returns>
        public int Add(InfiniteLine item)
        {
            m_InfiniteLineCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the InfiniteLine object from the collection.
        /// </summary>
        /// <infiniteLinem name="infiniteLine"></infiniteLinem>
        public void Remove(InfiniteLine item)
        {
            m_InfiniteLineCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the Ellipse object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(Ellipse item)
        {
            m_EllipseCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the Ellipse object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(Ellipse item)
        {
            m_EllipseCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the EllipticalArcTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(EllipticalArcTo item)
        {
            m_EllipticalArcToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the EllipticalArcTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(EllipticalArcTo item)
        {
            m_EllipticalArcToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the SplineStart object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(SplineStart item)
        {
            m_SplineStartCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the SplineStart object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(SplineStart item)
        {
            m_SplineStartCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the SplineKnot object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(SplineKnot item)
        {
            m_SplineKnotCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the SplineKnot object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(SplineKnot item)
        {
            m_SplineKnotCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the PolylineTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(PolylineTo item)
        {
            m_PolylineToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the PolylineTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(PolylineTo item)
        {
            m_PolylineToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the NURBSTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(NURBSTo item)
        {
            m_NURBSToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the NURBSTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(NURBSTo item)
        {
            m_NURBSToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the RelCubBezTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(RelCubBezTo item)
        {
            m_RelCubBezToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the RelCubBezTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(RelCubBezTo item)
        {
            m_RelCubBezToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the RelQuadBezTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(RelQuadBezTo item)
        {
            m_RelQuadBezToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the RelQuadBezTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(RelQuadBezTo item)
        {
            m_RelQuadBezToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the RelMoveTo object in the collection.
        /// </summary>
        /// <moveTom name="moveTo"></moveTom>
        /// <returns></returns>
        public int Add(RelMoveTo item)
        {
            m_RelMoveToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }


        /// <summary>
        /// Remove the RelMoveTo object from the collection.
        /// </summary>
        /// <moveTom name="moveTo"></moveTom>
        public void Remove(RelMoveTo item)
        {
            m_RelMoveToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the RelLineTo object in the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        /// <returns></returns>
        public int Add(RelLineTo item)
        {
            m_RelLineToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the RelLineTo object from the collection.
        /// </summary>
        /// <lineTom name="lineTo"></lineTom>
        public void Remove(RelLineTo item)
        {
            m_RelLineToCol.Remove(item);
            InnerList.Remove(item);
        }

        /// <summary>
        /// Add the RelEllipticalArcTo object in the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        /// <returns></returns>
        public int Add(RelEllipticalArcTo item)
        {
            m_RelEllipticalArcToCol.Add(item);
            item.Node.Parent = m_parent;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the RelEllipticalArcTo object from the collection.
        /// </summary>
        /// <ellipsem name="ellipse"></ellipsem>
        public void Remove(RelEllipticalArcTo item)
        {
            m_RelEllipticalArcToCol.Remove(item);
            InnerList.Remove(item);
        }

        #endregion Add remove

        #endregion Public methods

        #region Internal methods

        /// <summary>
        /// Gets the element at the zero-based index of the element.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Coordinate GetCoordinate(int IX)
        {
            foreach (Coordinate item in InnerList)
            {
                if (item.IX == IX)
                    return item;
            }
            return null;
        }

        

        #endregion

        #region Private methods
        private void Init()
        {
            m_MoveToCol = new MoveToCollection(m_parent);
            m_LineToCol = new LineToCollection(m_parent);
            m_ArcToCol = new ArcToCollection(m_parent);
            m_InfiniteLineCol = new InfiniteLineCollection(m_parent);
            m_EllipseCol = new EllipseCollection(m_parent);
            m_EllipticalArcToCol = new EllipticalArcToCollection(m_parent);
            m_SplineStartCol = new SplineStartCollection(m_parent);
            m_SplineKnotCol = new SplineKnotCollection(m_parent);
            m_PolylineToCol = new PolylineToCollection(m_parent);
            m_NURBSToCol = new NURBSToCollection(m_parent);
            
            m_RelMoveToCol = new RelMoveToCollection(m_parent);;
            m_RelLineToCol = new RelLineToCollection(m_parent);;
            m_RelEllipticalArcToCol = new RelEllipticalArcToCollection(m_parent);;
            m_RelCubBezToCol = new RelCubBezToCollection(m_parent);;
            m_RelQuadBezToCol = new RelQuadBezToCollection(m_parent);;
    
        }
        #endregion

	}
}
