using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that specify the coordinates of the vertices for the lines and arcs that make up the shape. If the shape has more than one path, there is a Geom element for each path.
	/// </summary>
	public class Geom : ICloneable
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private int m_JumpCount = 0;
        private bool m_IsInk = false;
        private bool m_HasArrow = true;
        private Node m_Node;
        private BoolValue m_NoFill = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_NoLine = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_NoShow = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_NoSnap = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_NoQuickDrag = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        #endregion

        #region Private fields
	    private CoordinateCollection m_CoordinateCol;
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Geom() : this(null)
        {
        }
        internal Geom(Node parent)
        {
            m_Node = new GeomNode(this, parent);
            Init();
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.Geom; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_NoFill.IsDefault &&
                       m_NoLine.IsDefault &&
                       m_NoShow.IsDefault &&
                       m_NoSnap.IsDefault &&
                       m_CoordinateCol.Count == 0 &&
                       m_NoQuickDrag.IsDefault;
            }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }      

        /// <summary>
        /// Collection of coordinates. It shows sequence of coordinates.
        /// </summary>
	    public CoordinateCollection CoordinateCol
	    {
	        get { return m_CoordinateCol; }
	    }

	    /// <summary>
	    ///Specifies whether a path can be filled.
	    /// </summary>
	    public BoolValue NoFill
	    {
	        get { return m_NoFill; }
            set { m_NoFill = value; }
	    }

	    /// <summary>
	    ///Specifies whether a line is drawn around the boundary of the path.
	    /// </summary>
	    public BoolValue NoLine
	    {
	        get { return m_NoLine; }
            set { m_NoLine = value; }
	    }

	    /// <summary>
	    ///Specifies whether a path is displayed on the drawing page.
	    /// </summary>
	    public BoolValue NoShow
	    {
	        get { return m_NoShow; }
            set { m_NoShow = value; }
	    }

	    /// <summary>
	    ///Specifies whether other shapes snap to a path.
	    /// </summary>
	    public BoolValue NoSnap
	    {
	        get { return m_NoSnap; }
            set { m_NoSnap = value; }
	    }

	    /// <summary>
	    /// Determines whether a shape can be selected or dragged when the user clicks the filled area defined by the Geometry section.
	    /// </summary>
	    public BoolValue NoQuickDrag
	    {
	        get { return m_NoQuickDrag; }
            set { m_NoQuickDrag = value; }
	    }

        /// <summary>
        /// Returns IX value for next shape's coordinate collection member.
        /// </summary>
        public int NextCoordinateIX
        {
            get
            {
                int res = 0;
                foreach (Coordinate coordinate in this.CoordinateCol)
                {
                    if (coordinate.IX >= res)
                        res = coordinate.IX + 1;
                }
                return res;
            }
        }

  

	    #endregion
        /// <summary>
        /// Returns whether has noly ellipse
        /// </summary>
        internal bool HasFormula()
        {
            bool res = false;
            if (CoordinateCol.Count == 0)
            {
                return false;
            }
            foreach (Coordinate item in this.CoordinateCol)
            {
                if (item is MoveTo)
                {
                    if ((item as MoveTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is LineTo)
                {
                    if ((item as LineTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is ArcTo)
                {
                   if ((item as ArcTo).IsHaveFormula)
                   {
                       return true;
                   }
                }
                else if (item is InfiniteLine)
                {
                    if ((item as InfiniteLine).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is Ellipse)
                {
                   if ((item as Ellipse).IsHaveFormula)
                   {
                       return true;
                   }
                }
                else if (item is EllipticalArcTo)
                {
                   if ((item as EllipticalArcTo).IsHaveFormula)
                   {
                       return true;
                   }
                }
                else if (item is SplineStart)
                {
                    if ((item as SplineStart).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is SplineKnot)
                {
                    if ((item as SplineKnot).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is PolylineTo)
                {
                    if ((item as PolylineTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is NURBSTo)
                {
                    if ((item as NURBSTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is RelCubBezTo)
                {
                    if ((item as RelCubBezTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is RelQuadBezTo)
                {
                    if ((item as RelQuadBezTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is RelMoveTo)
                {
                    if ((item as RelMoveTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is RelLineTo)
                {
                    if ((item as RelLineTo).IsHaveFormula)
                    {
                        return true;
                    }
                }
                else if (item is RelEllipticalArcTo)
                {
                    if ((item as RelEllipticalArcTo).IsHaveFormula)
                    {
                        return true;
                    }
                }

            }
            return res;

        }

        /// <summary>
        ///  The zero-based jump count for connector.
        /// </summary>
        internal int JumpCount
        {
            get { return m_JumpCount; }
            set { m_JumpCount = value; }
        }

        /// <summary>
        ///  Arrow.
        /// </summary>
        internal bool HasArrow
        {
            get { return m_HasArrow; }
            set { m_HasArrow = value; }
        }


        /// <summary>
        ///  Ink geom.
        /// </summary>
        internal bool IsInk
        {
            get { return m_IsInk; }
            set { m_IsInk = value; }
        }

        /// <summary>
        /// Returns whether has noly ellipse
        /// </summary>
        internal bool HasOnlyEllipse()
        {
            bool res = true;
            if (CoordinateCol.Count == 0)
            {
                return false;
            }
            foreach (Coordinate coordinate in this.CoordinateCol)
            {
                if (coordinate is Ellipse)
                {
                    continue;
                }
                else
                {
                    return false;
                }

            }
            return res;

        }
		#region Private methods
        private void Init()
        {
            m_CoordinateCol = new CoordinateCollection(Node);            
        }
        #endregion
        

        #region Internal Class

        internal class GeomNode : Node
        {
            #region Private fields
            private Geom m_obj;
            #endregion

            #region Public Constructors
            internal GeomNode(Geom obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GeomNode(Geom obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
            }
            #endregion
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>

        public object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
	}
}
