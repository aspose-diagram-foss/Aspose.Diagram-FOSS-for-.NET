using System;
namespace Aspose.Diagram
{
   
   
	/// <summary>
	/// Contains elements that control how the drawing page is formatted (appears) on the printer page.
	/// </summary>
	public class PrintProps : ICloneable
	{
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_PageLeftMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_PageRightMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_PageTopMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_PageBottomMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_ScaleX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_ScaleY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private IntValue m_PagesX = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private IntValue m_PagesY = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private BoolValue m_CenterX = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_CenterY = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_OnPage = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_PrintGrid = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private PrintPageOrientation m_PrintPageOrientation;
		private IntValue m_PaperKind = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private IntValue m_PaperSource = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 

        internal PrintProps(Node parent)
        {
            m_Node = new PrintPropsNode(this, parent);
            m_PrintPageOrientation = new PrintPageOrientation(this, PrintPageOrientationValue.Undefined);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.PrintPropsConst.PrintProps; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_PageLeftMargin.IsDefault &&
                       m_PageRightMargin.IsDefault &&
                       m_PageTopMargin.IsDefault &&
                       m_PageBottomMargin.IsDefault &&
                       m_ScaleX.IsDefault &&
                       m_ScaleY.IsDefault &&
                       m_PagesX.IsDefault &&
                       m_PagesY.IsDefault &&
                       m_CenterX.IsDefault &&
                       m_CenterY.IsDefault &&
                       m_OnPage.IsDefault &&
                       m_PrintGrid.IsDefault &&
                       m_PrintPageOrientation.IsDefault &&
                       m_PaperKind.IsDefault &&
                       m_PaperSource.IsDefault;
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
	    ///Specifies the margin at the left of the printed page.
	    /// </summary>
	    public DoubleValue PageLeftMargin
	    {
	        get { return m_PageLeftMargin; }
	    }

	    /// <summary>
	    ///Specifies the margin at the right of the printed page.
	    /// </summary>
	    public DoubleValue PageRightMargin
	    {
	        get { return m_PageRightMargin; }
	    }

	    /// <summary>
	    ///Specifies the margin at the top of the printer page.
	    /// </summary>
	    public DoubleValue PageTopMargin
	    {
	        get { return m_PageTopMargin; }
	    }

	    /// <summary>
	    ///Specifies the margin at the bottom of the printed page.
	    /// </summary>
	    public DoubleValue PageBottomMargin
	    {
	        get { return m_PageBottomMargin; }
	    }

	    /// <summary>
        ///Specifies the percentage of magnification of the drawing page on the printer page, in the x (horizontal) direction.
	    /// </summary>
	    public DoubleValue ScaleX
	    {
	        get { return m_ScaleX; }
	    }

	    /// <summary>
	    ///Specifies the percentage of magnification of the drawing page on the printer page, in the y (vertical) direction.
	    /// </summary>
	    public DoubleValue ScaleY
	    {
	        get { return m_ScaleY; }
	    }

	    /// <summary>
	    ///Determines the number of printer pages on which to fit the drawing page horizontally.
	    /// </summary>
	    public IntValue PagesX
	    {
	        get { return m_PagesX; }
	    }

	    /// <summary>
	    ///Determines the number of printer pages on which to fit the drawing page vertically.
	    /// </summary>
	    public IntValue PagesY
	    {
	        get { return m_PagesY; }
	    }

	    /// <summary>
	    ///Determines whether the drawing page is centered horizontally on the printed page.
	    /// </summary>
	    public BoolValue CenterX
	    {
	        get { return m_CenterX; }
	    }

	    /// <summary>
	    ///Determines whether the drawing page is centered vertically on the printed page.
	    /// </summary>
	    public BoolValue CenterY
	    {
	        get { return m_CenterY; }
	    }

	    /// <summary>
	    ///Indicates whether the drawing is printed on a specific number of printer pages.
	    /// </summary>
	    public BoolValue OnPage
	    {
	        get { return m_OnPage; }
	    }

	    /// <summary>
	    ///Specifies whether to print the grid when printing a document page.
	    /// </summary>
	    public BoolValue PrintGrid
	    {
	        get { return m_PrintGrid; }
	    }

	    /// <summary>
	    ///Determines whether the page is printed in portrait or landscape orientation.
	    /// </summary>
	    public PrintPageOrientation PrintPageOrientation
	    {
	        get { return m_PrintPageOrientation; }
	    }

	    /// <summary>
	    ///Specifies the type of paper on which to print the page.
	    /// </summary>
	    public IntValue PaperKind
	    {
	        get { return m_PaperKind; }
	    }

	    /// <summary>
	    ///Determines the paper source for the page.
	    /// </summary>
	    public IntValue PaperSource
	    {
	        get { return m_PaperSource; }
	    }

	    #endregion
        #region Internal Class

        internal class PrintPropsNode : Node
        {
            #region Private fields
            private PrintProps m_obj;
            #endregion

            #region Public Constructors
            internal PrintPropsNode(PrintProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PrintPropsNode(PrintProps obj)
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
            PrintProps copy = new PrintProps(Node);
            copy.m_Del = this.m_Del;
            copy.m_PageLeftMargin = (DoubleValue)this.m_PageLeftMargin.Clone();
            copy.m_PageRightMargin = (DoubleValue)this.m_PageRightMargin.Clone();
            copy.m_PageTopMargin = (DoubleValue)this.m_PageTopMargin.Clone();
            copy.m_PageBottomMargin = (DoubleValue)this.m_PageBottomMargin.Clone();
            copy.m_ScaleX = (DoubleValue)this.m_ScaleX.Clone();
            copy.m_ScaleY = (DoubleValue)this.m_ScaleY.Clone();
            copy.m_PagesX = (IntValue)this.m_PagesX.Clone();
            copy.m_PagesY = (IntValue)this.m_PagesY.Clone();
            copy.m_CenterX = (BoolValue)this.m_CenterX.Clone();
            copy.m_CenterY = (BoolValue)this.m_CenterY.Clone();
            copy.m_OnPage = (BoolValue)this.m_OnPage.Clone();
            copy.m_PrintGrid = (BoolValue)this.m_PrintGrid.Clone();
            copy.m_PrintPageOrientation = (PrintPageOrientation)this.m_PrintPageOrientation.Clone();
            copy.m_PaperKind = (IntValue)this.m_PaperKind.Clone();
            copy.m_PaperSource = (IntValue)this.m_PaperSource.Clone();
            return copy;
        }

        #endregion
    }
}
