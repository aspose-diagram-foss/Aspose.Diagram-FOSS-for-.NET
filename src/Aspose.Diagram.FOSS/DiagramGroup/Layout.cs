namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that control shape placement and connector routing settings.
	/// </summary>
    public class Layout
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private ShapePlaceStyle m_ShapePlaceStyle = new ShapePlaceStyle(ShapePlaceStyleValue.Undefined);
        private BoolValue m_ShapePermeableX = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_ShapePermeableY = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_ShapePermeablePlace = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private ShapeFixedCode m_ShapeFixedCode = new ShapeFixedCode(ShapeFixedCodeValue.Undefined);
        private ShapePlowCode m_ShapePlowCode = new ShapePlowCode(ShapePlowCodeValue.Undefined);
        private ShapeRouteStyle m_ShapeRouteStyle = new ShapeRouteStyle(ShapeRouteStyleValue.Undefined);
        private ConFixedCode m_ConFixedCode = new ConFixedCode(ConFixedCodeValue.Undefined);
        private ConLineJumpCode m_ConLineJumpCode = new ConLineJumpCode(ConLineJumpCodeValue.Undefined);
        private ConLineJumpStyle m_ConLineJumpStyle = new ConLineJumpStyle(ConLineJumpStyleValue.Undefined);
        private ConLineJumpDirX m_ConLineJumpDirX = new ConLineJumpDirX(ConLineJumpDirXValue.Undefined);
        private ConLineJumpDirY m_ConLineJumpDirY = new ConLineJumpDirY(ConLineJumpDirYValue.Undefined);
        private ShapePlaceFlip m_ShapePlaceFlip = new ShapePlaceFlip(ShapePlaceFlipValue.Undefined);
        private ConLineRouteExt m_ConLineRouteExt = new ConLineRouteExt(ConLineRouteExtValue.Undefined);
        private BoolValue m_ShapeSplit = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_ShapeSplittable = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_Relationships = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private IntValue m_DisplayLevel = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);

		#endregion

		#region Public Constructors 
        internal Layout(Node parent)
        {
            m_Node = new LayoutNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.LayoutConst.Layout; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_ShapePermeableX.IsDefault &&
                       m_ShapePermeableY.IsDefault &&
                       m_ShapePermeablePlace.IsDefault &&
                       m_ShapeFixedCode.IsDefault &&
                       m_ShapePlowCode.IsDefault &&
                       m_ShapeRouteStyle.IsDefault &&
                       m_ConFixedCode.IsDefault &&
                       m_ConLineJumpCode.IsDefault &&
                       m_ConLineJumpStyle.IsDefault &&
                       m_ConLineJumpDirX.IsDefault &&
                       m_ConLineJumpDirY.IsDefault &&
                       m_ShapePlaceFlip.IsDefault &&
                       m_ShapePlaceStyle.IsDefault &&
                       m_ConLineRouteExt.IsDefault &&
                       m_ShapeSplit.IsDefault &&
                       m_ShapeSplittable.IsDefault &&
                       m_DisplayLevel.IsDefault &&
                       m_Relationships.IsDefault;
            }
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
        /// Determines the placement style for children.
        /// </summary>
        public ShapePlaceStyle ShapePlaceStyle
	    {
	        get { return m_ShapePlaceStyle; }
	        set { m_ShapePlaceStyle = value; }
	    }

	    /// <summary>
	    /// Specifies whether a connector can route horizontally through a shape.
	    /// </summary>
	    public BoolValue ShapePermeableX
	    {
	        get { return m_ShapePermeableX; }
	    }

	    /// <summary>
	    /// Specifies whether a connector can route vertically through a shape.
	    /// </summary>
	    public BoolValue ShapePermeableY
	    {
	        get { return m_ShapePermeableY; }
	    }

	    /// <summary>
	    /// Specifies whether placeable shapes can be placed on top of a shape when a user selects Lay Out Shapes (Shapes menu).
	    /// </summary>
	    public BoolValue ShapePermeablePlace
	    {
	        get { return m_ShapePermeablePlace; }
	    }

	    /// <summary>
	    /// Specifies placement behavior for a placeable shape.
	    /// </summary>
	    public ShapeFixedCode ShapeFixedCode
	    {
	        get { return m_ShapeFixedCode; }
	    }

	    /// <summary>
	    /// Specifies whether a placeable shape moves away when you drag another placeable shape near the shape on the drawing page.
	    /// </summary>
	    public ShapePlowCode ShapePlowCode
	    {
	        get { return m_ShapePlowCode; }
	    }

	    /// <summary>
	    /// Specifies the routing style and direction for a connector on the drawing page.
	    /// </summary>
	    public ShapeRouteStyle ShapeRouteStyle
	    {
	        get { return m_ShapeRouteStyle; }
	    }

	    /// <summary>
	    /// Determines when a connector reroutes.
	    /// </summary>
	    public ConFixedCode ConFixedCode
	    {
	        get { return m_ConFixedCode; }
	    }

	    /// <summary>
	    /// Determines whether a connector jumps when two connectors cross,
	    /// </summary>
	    public ConLineJumpCode ConLineJumpCode
	    {
	        get { return m_ConLineJumpCode; }
	    }

	    /// <summary>
	    /// Determines the line jump style for line jumps on a dynamic connector.
	    /// </summary>
	    public ConLineJumpStyle ConLineJumpStyle
	    {
	        get { return m_ConLineJumpStyle; }
	    }

	    /// <summary>
	    /// Determines the line jump direction for line jumps occurring on a horizontal segment of a dynamic connector.
	    /// </summary>
	    public ConLineJumpDirX ConLineJumpDirX
	    {
	        get { return m_ConLineJumpDirX; }
	    }

	    /// <summary>
	    /// Determines the line jump direction for line jumps occurring on a vertical segment of a dynamic connector.
	    /// </summary>
	    public ConLineJumpDirY ConLineJumpDirY
	    {
	        get { return m_ConLineJumpDirY; }
	    }

	    /// <summary>
	    /// Specifies how a placeable shape flips and/or rotates on the page when a user selects Lay Out Shapes (Shapes menu).
	    /// </summary>
	    public ShapePlaceFlip ShapePlaceFlip
	    {
	        get { return m_ShapePlaceFlip; }
	    }

	    /// <summary>
	    /// Determines the appearance of a connector.
	    /// </summary>
	    public ConLineRouteExt ConLineRouteExt
	    {
	        get { return m_ConLineRouteExt; }
	    }

	    /// <summary>
	    /// Determines whether this shape can split shapes that are splittable.
	    /// </summary>
	    public BoolValue ShapeSplit
	    {
	        get { return m_ShapeSplit; }
	    }

	    /// <summary>
	    /// Determines whether this 1-D shape can be split.
	    /// </summary>
	    public BoolValue ShapeSplittable
	    {
	        get { return m_ShapeSplittable; }
	    }

	    /// <summary>
	    /// Stores the relationships between containers, lists, callouts, and shapes.
	    /// </summary>
        public BoolValue Relationships
	    {
	        get { return m_Relationships; }
	    }

	    /// <summary>
	    /// Determines the display level band (the relative range of Z-order grouping) for the shape.
	    /// </summary>
	    public IntValue DisplayLevel
	    {
	        get { return m_DisplayLevel; }
	    }

		#endregion

		#region Internal Class

		internal class LayoutNode : Node
        {
            #region Private fields
            private Layout m_obj;
            #endregion

            #region Public Constructors
            internal LayoutNode(Layout obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LayoutNode(Layout obj)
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
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Layout copy = new Layout(Node);

            copy.m_ConFixedCode = new ConFixedCode(ConFixedCodeValue.Undefined);
			copy.m_ConFixedCode.Value = this.ConFixedCode.Value;
			copy.m_ConFixedCode.Ufe = (UnitFormulaErr)this.ConFixedCode.Ufe.Clone();

            copy.m_ShapePlaceStyle = new ShapePlaceStyle(ShapePlaceStyleValue.Undefined);
            copy.m_ShapePlaceStyle.Value = this.m_ShapePlaceStyle.Value;
            copy.m_ShapePlaceStyle.Ufe = (UnitFormulaErr)this.m_ShapePlaceStyle.Ufe.Clone();

            copy.m_ShapePermeableX = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_ShapePermeableX.Value = this.m_ShapePermeableX.Value;
            copy.m_ShapePermeableX.Ufe = (UnitFormulaErr)this.m_ShapePermeableX.Ufe.Clone();

            copy.m_ShapePermeableY = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_ShapePermeableY.Value = this.m_ShapePermeableY.Value;
            copy.m_ShapePermeableY.Ufe = (UnitFormulaErr)this.m_ShapePermeableY.Ufe.Clone();

            copy.m_ShapePermeablePlace = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_ShapePermeablePlace.Value = this.m_ShapePermeablePlace.Value;
            copy.m_ShapePermeablePlace.Ufe = (UnitFormulaErr)this.m_ShapePermeablePlace.Ufe.Clone();

            copy.m_ShapeFixedCode = new ShapeFixedCode(ShapeFixedCodeValue.Undefined);
            copy.m_ShapeFixedCode.Value = this.m_ShapeFixedCode.Value;
            copy.m_ShapeFixedCode.Ufe = (UnitFormulaErr)this.m_ShapeFixedCode.Ufe.Clone();

            copy.m_ShapePlowCode = new ShapePlowCode(ShapePlowCodeValue.Undefined);
            copy.m_ShapePlowCode.Value = this.m_ShapePlowCode.Value;
            copy.m_ShapePlowCode.Ufe = (UnitFormulaErr)this.m_ShapePlowCode.Ufe.Clone();

            copy.m_ShapeRouteStyle = new ShapeRouteStyle(ShapeRouteStyleValue.Undefined);
            copy.m_ShapeRouteStyle.Value = this.m_ShapeRouteStyle.Value;
            copy.m_ShapeRouteStyle.Ufe = (UnitFormulaErr)this.m_ShapeRouteStyle.Ufe.Clone();

            copy.m_ConFixedCode = new ConFixedCode(ConFixedCodeValue.Undefined);
            copy.m_ConFixedCode.Value = this.m_ConFixedCode.Value;
            copy.m_ConFixedCode.Ufe = (UnitFormulaErr)this.m_ConFixedCode.Ufe.Clone();

            copy.m_ConLineJumpCode = new ConLineJumpCode(ConLineJumpCodeValue.Undefined);
            copy.m_ConLineJumpCode.Value = this.m_ConLineJumpCode.Value;
            copy.m_ConLineJumpCode.Ufe = (UnitFormulaErr)this.m_ConLineJumpCode.Ufe.Clone();

            copy.m_ConLineJumpStyle = new ConLineJumpStyle(ConLineJumpStyleValue.Undefined);
            copy.m_ConLineJumpStyle.Value = this.m_ConLineJumpStyle.Value;
            copy.m_ConLineJumpStyle.Ufe = (UnitFormulaErr)this.m_ConLineJumpStyle.Ufe.Clone();

            copy.m_ConLineJumpDirX = new ConLineJumpDirX(ConLineJumpDirXValue.Undefined);
            copy.m_ConLineJumpDirX.Value = this.m_ConLineJumpDirX.Value;
            copy.m_ConLineJumpDirX.Ufe = (UnitFormulaErr)this.m_ConLineJumpDirX.Ufe.Clone();

            copy.m_ConLineJumpDirY = new ConLineJumpDirY(ConLineJumpDirYValue.Undefined);
            copy.m_ConLineJumpDirY.Value = this.m_ConLineJumpDirY.Value;
            copy.m_ConLineJumpDirY.Ufe = (UnitFormulaErr)this.m_ConLineJumpDirY.Ufe.Clone();

            copy.m_ShapePlaceFlip = new ShapePlaceFlip(ShapePlaceFlipValue.Undefined);
            copy.m_ShapePlaceFlip.Value = this.m_ShapePlaceFlip.Value;
            copy.m_ShapePlaceFlip.Ufe = (UnitFormulaErr)this.m_ShapePlaceFlip.Ufe.Clone();

            copy.m_ConLineRouteExt = new ConLineRouteExt(ConLineRouteExtValue.Undefined);
            copy.m_ConLineRouteExt.Value = this.m_ConLineRouteExt.Value;
            copy.m_ConLineRouteExt.Ufe = (UnitFormulaErr)this.m_ConLineRouteExt.Ufe.Clone();

            copy.m_ShapeSplit = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_ShapeSplit.Value = this.m_ShapeSplit.Value;
            copy.m_ShapeSplit.Ufe = (UnitFormulaErr)this.m_ShapeSplit.Ufe.Clone();

            copy.m_ShapeSplittable = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_ShapeSplittable.Value = this.m_ShapeSplittable.Value;
            copy.m_ShapeSplittable.Ufe = (UnitFormulaErr)this.m_ShapeSplittable.Ufe.Clone();

            copy.m_Relationships = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_Relationships.Value = this.m_Relationships.Value;
            copy.m_Relationships.Ufe = (UnitFormulaErr)this.m_Relationships.Ufe.Clone();

            copy.m_DisplayLevel = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
            copy.m_DisplayLevel.Value = this.m_DisplayLevel.Value;
            copy.m_DisplayLevel.Ufe = (UnitFormulaErr)this.m_DisplayLevel.Ufe.Clone();

            copy.Del = this.Del;
            return copy;
        }
        #endregion
    }
}
