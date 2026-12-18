using System;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Themes;
using Aspose.Diagram.Internal.Rendering;
using System.Drawing;

namespace Aspose.Diagram
{
    /// <summary>
    /// Contains elements that define a page in the document.
    /// </summary>

    public class Page : IPage, IDisposable
	{
#region Private fields

        private int m_Id = ShareConst.IntDefault;
        //for sorting while reading vsd
        private int m_IdIndex = int.MaxValue;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private BOOL m_Background = ShareConst.BoolDefault;
        private Page m_BackPage = null;
        private int m_BackPageID = ShareConst.IntDefault_;
        private double m_ViewScale = ShareConst.DoubleDefault;
        private double m_ViewCenterX = ShareConst.DoubleDefault;
        private double m_ViewCenterY = ShareConst.DoubleDefault;
        private int m_ReviewerID = ShareConst.IntDefault_;
        private Page m_AssociatedPage = null;
        private int m_AssociatedPageID = ShareConst.IntDefault_;
        private Diagram m_Diagram;
        private PageSheet m_PageSheet;
        private ShapeCollection m_Shapes;
        private ConnectCollection m_Connects;
        private Node m_Node;
        private PageCollection m_pages ;
        private string m_relId = null;
        private Theme m_theme = null;
        private long m_ticks = DateTime.Now.Ticks;
        private bool m_splitMultiPages = false;
        private bool m_print = false;
        private int m_splitXPageIndex = ShareConst.IntDefault_;
        private int m_splitYPageIndex = ShareConst.IntDefault_;
        private int m_printIndex = ShareConst.IntDefault_;
        private int m_printCount = ShareConst.IntDefault_;
        private int m_xscale = ShareConst.IntDefault_;
        private int m_yscale = ShareConst.IntDefault_;

        internal const int CHANGE_FLAG_PAGE = 0x01;
        internal const int CHANGE_FLAG_SHAPES = 0x02;
        internal const int CHANGE_FLAG_PROTECT = 0x04;
        internal const int CHANGE_FLAG_SHAPE = 0x08;
        internal const int CHANGE_FLAG_HYPERLINK = 0x80;

        private int m_ChangedFlags = 0x00;

        internal void MarkChanged(int feature)
        {
            m_ChangedFlags |= feature;
        }
        internal bool IsChanged()
        {
            if (m_ChangedFlags != 0)
            {
                return true;
            }
            if (this.Shapes.IsChanged())
            {
                return true;
            }
            return false;
        }
        internal void ClearChanged()
        {
            m_ChangedFlags = 0;
            this.Shapes.ClearChanged();
        }
        #endregion

        #region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
		public Page() : this(null)
		{
		}

        /// <summary>
        /// Constructor.
        /// </summary>
        public Page(int ID)
            : this(null)
        {
            m_Id = ID;
        }

        internal Page(Node parent)
        {
            m_Node = new PageNode(this, parent);
            Init();
        }
#endregion

#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal void SetInternalDiagram(Diagram d)
        {
            m_Diagram = d;          

        }

        internal string NodeName
        {
            get { return PageConst.Page; }
        }
        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.IntDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_Background == ShareConst.BoolDefault &&
                       m_BackPage == null &&
                       m_ViewScale == ShareConst.DoubleDefault &&
                       m_ViewCenterX == ShareConst.DoubleDefault &&
                       m_ViewCenterY == ShareConst.DoubleDefault &&
                       m_ReviewerID == ShareConst.IntDefault_ &&
                       m_AssociatedPage == null;
            }
        }
        /// <summary>
        /// Defines whether split diagram to multi pages according to page's setting.
        /// </summary>
        /// <remarks>
        /// Default value is false.
        /// </remarks>
        internal bool SplitMultiPages
        {
            get { return this.m_splitMultiPages; }
            set { this.m_splitMultiPages = value; }
        }

        /// <summary>
        /// Defines whether print grid.
        /// </summary>
        /// <remarks>
        /// Default value is false.
        /// </remarks>
        internal bool IsPrintGrid
        {
            get { return this.m_print; }
            set { this.m_print = value; }
        }
        internal int SplitXPageIndex
        {
            get { return this.m_splitXPageIndex; }
            set { this.m_splitXPageIndex = value; }
        }
        internal int SplitYPageIndex
        {
            get { return this.m_splitYPageIndex; }
            set { this.m_splitYPageIndex = value; }
        }

        internal int PrintIndex
        {
            get { return this.m_printIndex; }
            set { this.m_printIndex = value; }
        }

        internal int PrintCount
        {
            get { return this.m_printCount; }
            set { this.m_printCount = value; }
        }
        internal int YScale
        {
            get { return this.m_yscale; }
            set { this.m_yscale = value; }
        }
        internal int XScale
        {
            get { return this.m_xscale; }
            set { this.m_xscale = value; }
        }
        /// <summary>
        /// Page collection.
        /// </summary>
        public PageCollection Pages
        {
            get
            {

                return this.m_pages;
            }

            set { m_pages = value; }
        }
		/// <summary>
		/// Shape collection.
		/// </summary>
		public ShapeCollection Shapes
		{
			get
			{

				return m_Shapes;
			}
		}
        /// <summary>
        /// Contains elements that define the page sheet for a Page or Master element.
        /// </summary>
        public PageSheet PageSheet
        {
            get { return m_PageSheet; }
        }
        /// <summary>
        /// Contains a Connect element for each connection between two shapes in a drawing.
        /// </summary>
        public ConnectCollection Connects
        {
            get { return m_Connects; }
        }

        /// <summary>
        /// The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_Id; }
            set { m_Id = value; }
        }
        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        /// <summary>
        /// The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }
        /// <summary>
        /// A flag indicating if the page is a background page.
        /// </summary>
        public BOOL Background
        {
            get { return m_Background; }
            set { m_Background = value; }
        }
        /// <summary>
        /// The page's background page.
        /// </summary>
        public Page BackPage
        {
            get 
            {
                if (BackPageID != ShareConst.IntDefault_)
                {
                    return this.GetDiagram().Pages.GetPage(BackPageID);
                }
                return m_BackPage; 
            }
            set
            { 
                m_BackPage = value;
                if (m_BackPage != null)
                {
                    m_BackPageID = m_BackPage.ID;
                }
            }
        }

        internal int BackPageID
        {
            get { return m_BackPageID; }
            set { m_BackPageID = value; }
        }
        /// <summary>
        /// The default magnification factor to use when a new view (window) of the page is opened. For example, 1 = 100%; 1.5 = 150%, and so on.
        /// </summary>
        public double ViewScale
        {
            get { return m_ViewScale; }
            set { m_ViewScale = value; }
        }
        /// <summary>
        /// ViewCenterX and ViewCenterY specify a center point on a page that a new view (window) assumes when it is opened initially.
        /// </summary>
        public double ViewCenterX
        {
            get { return m_ViewCenterX; }
            set { m_ViewCenterX = value; }
        }
        /// <summary>
        /// ViewCenterX and ViewCenterY specify a center point on a page that a new view (window) assumes when it is opened initially.
        /// </summary>
        public double ViewCenterY
        {
            get { return m_ViewCenterY; }
            set { m_ViewCenterY = value; }
        }
        /// <summary>
        /// The ID of the reviewer associated with the markup overlay.
        /// </summary>
        public int ReviewerID
        {
            get { return m_ReviewerID; }
            set { m_ReviewerID = value; }
        }
        /// <summary>
        /// The ID of the original drawing page that was marked up on separate markup overlays by reviewers of the drawing.
        /// </summary>
        public Page AssociatedPage
        {
            get { return m_AssociatedPage; }
            set { m_AssociatedPage = value; }
        }
        /// <summary>
        /// Apply a preset theme to this page
        /// </summary>
        public PresetThemeValue PresetTheme
        {
            set
            {
                this.MarkChanged(Page.CHANGE_FLAG_PAGE);
                this.GetDiagram().Themes.ConfirmThemeImported((int)value);
                Theme.SetPresetTheme(this.PageSheet.ThemeProps, value);
            }
        }
        /// <summary>
        /// Apply a preset theme variant to this page
        /// </summary>
        public PresetThemeVariantValue PresetThemeVariant
        {
            set
            {
                Theme.SetPresetThemeVariant(this.PageSheet.ThemeProps, value);
            }
        }
        /// <summary>
        /// Apply a preset theme variant quickstyle to this page
        /// </summary>
        public PresetQuickStyleValue PresetThemeQuickStyle
        {
            set
            {
                Theme.SetPresetThemeQuickStyle(this.PageSheet.ThemeProps, value);
            }
        }
        

        internal string RelId
        {
            get { return m_relId; }
            set { m_relId = value; }
        }

        internal Theme Theme
        {
            get { return m_theme; }
            set { m_theme = value; }
        }
        
        internal int Index
        {
            get
            {
                PageCollection pages = this.GetDiagram().Pages;
                for (int i = 0; i < pages.Count; i++)
                {
                    Page p = pages[i];
                    if (p == this)
                        return i;
                }
                return -1;
            }
        }

#endregion

#region Public methods

        ///// <summary>
        ///// Copy Page from source.
        ///// </summary>
        public void Copy(Page source)
        {
            m_PageSheet = new PageSheet(Node);
            m_PageSheet.Copy(source.m_PageSheet);
            this.Name = source.Name;
            this.NameU = source.NameU;
            this.m_Shapes = new ShapeCollection(Node);
            foreach(Shape shape in source.Shapes)
            {
                Shape newShape = new Shape(this.Shapes.Node);
                newShape.Page = this;
                newShape.Copy(shape);
                this.Shapes.Add(newShape);
            }
            if(source.m_BackPage != null)
            {
                m_BackPage = new Page();
                this.m_BackPage.Copy(source.m_BackPage);
                this.m_BackPage.ID = source.m_BackPage.ID;
                this.m_BackPageID = source.m_BackPage.ID;
            }
            this.m_Connects = new ConnectCollection(Node);
            foreach (Connect conn in source.Connects)
            {
                Connect newConn = new Connect();
                newConn =(Connect) conn.Clone();
                this.m_Connects.Add(newConn);
            }
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            m_BackPage = null;
            m_AssociatedPage = null;
            m_PageSheet = null;
            if (m_Shapes != null)
            {
                m_Shapes.Dispose();
            }
            m_Shapes = null;
            m_Connects = null;

            m_pages = null;
            m_theme = null;

            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Applies style for full page.
        /// </summary>
        /// <param name="textStyle">text Style id.</param>
        /// <param name="lineStyle">line Style id.</param>
        /// <param name="fillStyle">fill Style id.</param>
        /// <remarks>
        /// Default value is -1.
        /// </remarks>
        public void ApplyStyle(int textStyle,int lineStyle,int fillStyle)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            if (this.GetDiagram() != null)
            {
                foreach (Shape shape in this.Shapes)
                {
                    if (lineStyle != -1)
                    {
                        shape.LineStyle = this.m_Diagram.StyleSheets.GetStyleSheet(lineStyle);
                    }

                    if (textStyle != -1)
                    {
                        shape.TextStyle = this.m_Diagram.StyleSheets.GetStyleSheet(textStyle);
                    }

                    if (fillStyle != -1)
                    {
                        shape.FillStyle = this.m_Diagram.StyleSheets.GetStyleSheet(fillStyle);
                    }
                }

            }
        }

        /// <summary>
        /// Moves the page to another location in the pages.
        /// </summary>
        /// <param name="index">Destination page index.</param>
        public void MoveTo(int index)
        {
            this.Pages = this.GetDiagram().Pages;
            this.Pages.Remove(this);
            this.Pages.Insert(index, this);
        }


        /// <summary>
        /// Adds shape created by master on page with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="masterName">Master's name.</param>
        /// <param name="isCalculate">Is Calculate shape or not.</param> 
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY, string masterName,bool isCalculate)
        {
            return this.AddShape(pinX, pinY, ShareConst.DoubleDefault,
                ShareConst.DoubleDefault, masterName,isCalculate);
        }

        /// <summary>
        /// Adds shape created by master on page with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape in inches.</param>
        /// <param name="height">Specifies the height of the shape in inches.</param>       
        /// <param name="masterName">Master's name.</param>
        /// <param name="isCalculate">Is Calculate shape or not.</param> 
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY,
    double width, double height, string masterName, bool isCalculate)
        {
            Shape newShape = new Shape();
            Shape masterShape = null;
            Master master = this.GetMaster(masterName);
            if (!(master.Shapes.Count > 10 && master.Shapes[0].Type == TypeValue.Shape))
            {
                masterShape = master.Shapes[0];
                newShape.XForm = (XForm)masterShape.XForm.Clone();
            }
            else
            {
                newShape.XForm.Width.Value = master.PageSheet.PageProps.PageWidth.Value;
                newShape.XForm.Height.Value = master.PageSheet.PageProps.PageHeight.Value;
            }
            FormulasHelper.SetInheritedFormulas(newShape.XForm);
            //51153 need clear the formula for pinxy
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;

                if (masterShape == null || (masterShape.XForm.PinX.Ufe.IsDefault || FormulasParser.IsSimpleFormula(masterShape.XForm.PinX.Ufe.F)))
                {
                    FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
                }
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                if (masterShape == null || (masterShape.XForm.PinY.Ufe.IsDefault || FormulasParser.IsSimpleFormula(masterShape.XForm.PinX.Ufe.F)))
                {
                    FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
                }
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);
            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }
            newShape.Page = this;
            return this.AddShape(newShape, masterName ,isCalculate);
        }

        /// <summary>
        /// Adds shape created by master on page with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="masterName">Master's name.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY, string masterName)
        {
            return this.AddShape(pinX, pinY, ShareConst.DoubleDefault,
                ShareConst.DoubleDefault, masterName);
        }

        /// <summary>
        /// Adds shape created by master on page with defined PinX,PinY,Width and Height.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape in inches.</param>
        /// <param name="height">Specifies the height of the shape in inches.</param>
        /// <param name="masterName">Master's name.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY,
            double width, double height, string masterName)
        {
            Shape newShape = new Shape();
            Shape masterShape = null;
            Master master = this.GetMaster(masterName);
            if (!(master.Shapes.Count > 10 && master.Shapes[0].Type == TypeValue.Shape))
            {
                masterShape = master.Shapes[0];
                newShape.XForm = (XForm)masterShape.XForm.Clone();
            }
            else
            {
                newShape.XForm.Width.Value = master.PageSheet.PageProps.PageWidth.Value;
                newShape.XForm.Height.Value = master.PageSheet.PageProps.PageHeight.Value;
            }
            FormulasHelper.SetInheritedFormulas(newShape.XForm);
            //51153 need clear the formula for pinxy
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;

                if (masterShape==null || (masterShape.XForm.PinX.Ufe.IsDefault || FormulasParser.IsSimpleFormula(masterShape.XForm.PinX.Ufe.F)))
                {
                    FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
                }
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                if (masterShape == null || (masterShape.XForm.PinY.Ufe.IsDefault || FormulasParser.IsSimpleFormula(masterShape.XForm.PinX.Ufe.F)))
                {
                    FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
                }
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);
            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }
            newShape.Page = this;
            return this.AddShape(newShape, masterName);
        }

        /// <summary>
        /// Adds shape created by master to specific page.
        /// </summary>
        /// <param name="newShape">New shape object<see cref="Aspose.Diagram.Shape"/>.</param>
        /// <param name="masterName">Master's name.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(Shape newShape,string masterName)
        {
            if (newShape == null)
                Except.DiagramException(Resource.GetString("shapenullerr"));
            Master master = this.GetMaster(masterName);
            return this.AddShape(newShape, master,true);
        }

        /// <summary>
        /// Adds shape created by master to specific page.
        /// </summary>
        /// <param name="newShape">New shape object<see cref="Aspose.Diagram.Shape"/>.</param>
        /// <param name="masterName">Master's name.</param>
        /// <param name="isCalculate">Master's name.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        internal long AddShape(Shape newShape, string masterName,bool isCalculate)
        {
            if (newShape == null)
                Except.DiagramException(Resource.GetString("shapenullerr"));
            Master master = this.GetMaster(masterName);
            return this.AddShape(newShape, master, isCalculate);
        }
        

         /// <summary>
	    /// Adds comment to a shape with shape's id.
	    /// </summary>
        /// <param name="shapeID"> The ID of shape which is adding comment.</param>
	    /// <param name="comment">Comment's string.</param>
	    public void AddComment(long shapeID, string comment)
	    {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Annotation annotation = new Annotation(this.m_PageSheet.Node);
            annotation.Comment.Value = comment;
	        annotation.ShapeID = (int)shapeID;
            annotation.IX = m_PageSheet.Annotations.Count;
        
            annotation.LangID.Value = 1033;
            annotation.MarkerIndex.Value = m_PageSheet.Annotations.Count;
            annotation.Date.Value = new DateTime(this.m_ticks);
	        Diagram diagram = m_Diagram;
            if (diagram != null && diagram.DocumentSheet.Reviewers.Count == 0)
	        {
                Reviewer author = new Reviewer(diagram.DocumentSheet.Node);
	            author.ReviewerID.Value = 1;
	            annotation.ReviewerID.Value = 1;
	            diagram.DocumentSheet.Reviewers.Add(author);
	        }
            else if (annotation.ReviewerID.IsDefault)
            {
                annotation.ReviewerID.Value = 1;
            }

            m_PageSheet.Annotations.Add(annotation);
	        m_ticks += TimeSpan.TicksPerSecond;

	    }
 
	    /// <summary>
	    /// Adds comment to a shape.
	    /// </summary>
	    /// <param name="shape">Specifies the shape which is adding comment  .</param>
	    /// <param name="comment">Comment's string.</param>
	    public void AddComment(Shape shape, string comment)
	    {
	        int id = (int) shape.ID;
            AddComment(id,comment);
	    }

	    /// <summary>
        /// Adds comment with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the comment's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the comment's pin (center of rotation) in relation to the page.</param>
        /// <param name="comment">Comment's string.</param>
        public void AddComment(double pinX, double pinY,string comment)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Annotation annotation = new Annotation(this.m_PageSheet.Node);
            annotation.X.Value = pinX;
            annotation.Y.Value = pinY;
            annotation.Comment.Value = comment;
            annotation.IX = m_PageSheet.Annotations.Count;
            annotation.ReviewerID.Value = 1;
            annotation.LangID.Value = 1033;

            Diagram diagram = m_Diagram;
            if (diagram != null && diagram.DocumentSheet.Reviewers.Count == 0)
            {
                Reviewer author = new Reviewer(diagram.DocumentSheet.Node);
                author.ReviewerID.Value = 1;
                annotation.ReviewerID.Value = 1;
                diagram.DocumentSheet.Reviewers.Add(author);
            }
            annotation.MarkerIndex.Value = m_PageSheet.Annotations.Count;
            annotation.Date.Value = new DateTime(this.m_ticks);
            m_PageSheet.Annotations.Add(annotation);
            m_ticks += TimeSpan.TicksPerSecond;

        }

	    

        /// <summary>
        /// Adds Text with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the text's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the text's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the text.</param>
        /// <param name="height">Specifies the height of the text.</param>
        /// <param name="text">text string.</param>
        /// <param name="fontName">text font name.</param>
        /// <param name="fontColor">text font color.</param>
        /// <param name="size">text font size.</param>
        /// <returns>Returns a shape object that represents the new text object.</returns>
        public Shape AddText(double pinX, double pinY, double width, double height, string text, string fontName,string fontColor, double size)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape shape = new Shape(this.Shapes.Node);
            shape.Diagram = m_Diagram;
            shape.Type = TypeValue.Shape;
            shape.XForm.Width.Value = width;
            shape.XForm.Height.Value = height;
            shape.XForm.PinX.Value = pinX;
            shape.XForm.PinY.Value = pinY;
            shape.XForm.LocPinX.Value = width / 2;
            shape.XForm.LocPinY.Value = height / 2;
            shape.XForm.Angle.Value = 0;
            shape.Text.Value.Add(new Txt(text));
            shape.Line.LineColor.Value = "0";
            shape.Line.LinePattern.Value = 0;
            shape.ID = GetNextShapeId();
            shape.Fill.FillForegnd.Value = "#ffffff";
            shape.Fill.FillBkgnd.Value = "#000000";
            shape.Fill.FillPattern.Value = 1;
            shape.Fill.ShdwForegnd.Value = "#000000";
            shape.Fill.ShdwBkgnd.Value = "#ffffff";
            shape.Fill.ShdwPattern.Value = 0;
            shape.Fill.FillForegndTrans.Value = 1;
            Aspose.Diagram.Char ch = new Aspose.Diagram.Char(shape.Node);
            shape.Chars.Add(ch);
            ch.IX = 0;
            ch.FontName.Value = fontName;
            ch.Color.Value = fontColor;
            ch.Size.Value = size;

            ShapeManipulationHelper.AddRangeShape(width, height, shape);

            int idx = this.Shapes.Add(shape);
            return shape;
        }

        /// <summary>
        /// Adds Text with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the text's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the text's pin (center of rotation) in relation to the page.</param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="text">text string.</param>
        /// <returns>Returns a shape object that represents the new text object.</returns>
        public Shape AddText(double pinX, double pinY,double width, double height, string text)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape shape = new Shape();
            shape.Diagram = GetDiagram();
            shape.Type = TypeValue.Shape;
            shape.XForm.Width.Value = width;
            shape.XForm.Height.Value = height;
            shape.XForm.PinX.Value = pinX;
            shape.XForm.PinY.Value = pinY;
            shape.XForm.LocPinX.Value = width/2;
            shape.XForm.LocPinY.Value = height/2;
            shape.XForm.Angle.Value = 0;
            shape.Text.Value.Add(new Txt(text));
            shape.Line.LineColor.Value =  "0";
            shape.Line.LinePattern.Value = 0;
            shape.ID = GetNextShapeId();
            shape.Fill.FillForegnd.Value = "#ffffff";
            shape.Fill.FillBkgnd.Value = "#000000";
            shape.Fill.FillPattern.Value = 1;
            shape.Fill.ShdwForegnd.Value = "#000000";
            shape.Fill.ShdwBkgnd.Value = "#ffffff";
            shape.Fill.ShdwPattern.Value = 0;
            shape.Fill.FillForegndTrans.Value = 1;
            ShapeManipulationHelper.AddRangeShape(width,height,shape);

            int idx = this.Shapes.Add(shape);
            return shape;
        }
        /// <summary>
        /// The process of drawing a single line.
        /// </summary>
        /// <param name="beginX">Specifies the begin x-coordinate of the shape's position in relation to the page.</param>
        /// <param name="beginY">Specifies the begin y-coordinate of the shape's position in relation to the page.</param>
        /// <param name="endX">Specifies the end x-coordinate of the shape's position in relation to the page.</param>
        /// <param name="endY">Specifies the end y-coordinate of the shape's position in relation to the page.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long DrawLine(double beginX, double beginY, double endX, double endY)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape newShape = new Shape();
            newShape.Diagram = GetDiagram();
            if (beginX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = (beginX + endX) / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.PinX, "(BeginX+EndX)/2");
                newShape.XForm.Width.Value = Math.Sqrt(Math.Pow(endX - beginX, 2) + Math.Pow(endY - beginY, 2));
                FormulasHelper.RewriteFormulas(newShape.XForm.Width, "SQRT((EndX-BeginX)^2+(EndY-BeginY)^2)");
                newShape.XForm.LocPinX.Value = newShape.XForm.Width.Value / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.LocPinX, "Width*0.5");
                newShape.XForm.FlipX.Value = 0;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.FlipX);
            }
            if (beginY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = (beginY + endY) / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.PinY, "(BeginY+EndY)/2");
                newShape.XForm.Height.Value = 0;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
                newShape.XForm.LocPinY.Value = newShape.XForm.Height.Value / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.LocPinY, "Height*0.5");
                newShape.XForm.Angle.Value = Math.Atan2(endY - beginY, endX - beginX);
                FormulasHelper.RewriteFormulas(newShape.XForm.Angle, "ATAN2(EndY-BeginY,EndX-BeginX)");
                newShape.XForm.FlipY.Value = 0;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.FlipY);
            }
            newShape.XForm1D.BeginX.Value = beginX >endX?beginX:endX;
            newShape.XForm1D.BeginY.Value = beginY;
            newShape.XForm1D.EndX.Value = beginX>endX?endX:beginX;
            newShape.XForm1D.EndY.Value = endY;
            FormulasHelper.SetEmptyFormulas(newShape.XForm1D.BeginX);
            FormulasHelper.SetEmptyFormulas(newShape.XForm1D.BeginY);
            FormulasHelper.SetEmptyFormulas(newShape.XForm1D.EndX);
            FormulasHelper.SetEmptyFormulas(newShape.XForm1D.EndY);

            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);

            PointF[] ps = new PointF[] { new PointF(0, 0), new PointF((float)newShape.XForm.Width.Value, 0) };
            GeomsHelper.AddLineTo(newShape, ps);
            foreach (Coordinate coord in newShape.Geoms[0].CoordinateCol)
            {
                if (coord is MoveTo)
                {
                    ((MoveTo)coord).X.Ufe.F = "Width*0";
                }
                else if (coord is LineTo)
                {
                    ((LineTo)coord).X.Ufe.F = "Width*1";
                }
            }
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);

            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }

        /// <summary>
        /// The process of drawing rectangle.
        /// </summary>
        /// <param name="x1">Specifies the x-coordinate representing the lower-left corner of the rectangle</param>
        /// <param name="y1">Specifies the y-coordinate representing the lower-left corner of the rectangle</param>
        /// <param name="x2">Specifies the x-coordinate representing the top-right corner of the rectangle</param>
        /// <param name="y2">Specifies the y-coordinate representing the top-right corner of the rectangle</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long DrawRectangle(double x1, double y1, double x2, double y2)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape newShape = new Shape();
            newShape.Diagram = GetDiagram();
            double pinX = (x2 + x1)/2;
            double pinY = (y1 + y2)/2;
            double width = x2 - x1;
            double height = y2 - y1;
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);
                newShape.XForm.LocPinX.Value = height / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.LocPinX, "Width*0.5");
            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);

                newShape.XForm.LocPinY.Value = height / 2;
                FormulasHelper.RewriteFormulas(newShape.XForm.LocPinY, "Height*0.5");
            }
            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddRectangle(newShape);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);


            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }

        /// <summary>
        /// The process of drawing line.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape</param>
        /// <param name="height">Specifies the height of the shape</param>
        /// <param name="xyArray">An array of alternating x and y values that defines points in the new shape</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long DrawLine(double pinX, double pinY,
          double width, double height, double[] xyArray)
        {
            int len = xyArray.Length / 2;
            PointF[] points = new PointF[len];
            for (int i = 0; i < xyArray.Length; i += 2)
            {
                points[i / 2] = new PointF();
                points[i / 2].X = (float)xyArray[i];
                points[i / 2].Y = (float)xyArray[i + 1];
            }

            return DrawLine(pinX, pinY, width, height, points);
        }

        /// <summary>
        /// The process of drawing line.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape</param>
        /// <param name="height">Specifies the height of the shape</param>
        /// <param name="points">Specifies the points of the line</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public
        long DrawLine(double pinX, double pinY,
          double width, double height, PointF[] points)
        {
            Shape newShape = new Shape();
            newShape.Diagram = this.GetDiagram();
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);

            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }
            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddLineTo(newShape, points);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);
 

            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }

        /// <summary>
        /// The process of drawing owal.
        /// </summary>
        /// <param name="x1">Specifies the x-coordinate representing the lower-left corner of the rectangle</param>
        /// <param name="y1">Specifies the y-coordinate representing the lower-left corner of the rectangle</param>
        /// <param name="x2">Specifies the x-coordinate representing the top-right corner of the rectangle</param>
        /// <param name="y2">Specifies the y-coordinate representing the top-right corner of the rectangle</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long DrawOwal(double x1, double y1, double x2, double y2)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape newShape = new Shape();
            newShape.Diagram = this.GetDiagram();
            double pinX = (x2 + x1) / 2;
            double pinY = (y1 + y2) / 2;
            double width = x2 - x1;
            double height = y2 - y1;
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);

            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);
                newShape.XForm.LocPinX.Value = width / 2;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.LocPinX);

            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
                newShape.XForm.LocPinY.Value = height / 2;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.LocPinY);
            }
            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddEllipse(newShape, pinX, pinY, width, height);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);

            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }


        /// <summary>
        /// The process of drawing Polyline.
        /// </summary>
        /// <param name="xyArray">An array of alternating x and y values that defines points in the new shape</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long DrawPolyline(double[] xyArray)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            int len = xyArray.Length / 2;
            PointF[] points = new PointF[len];
            for (int i = 0; i < xyArray.Length; i += 2)
            {
                points[i / 2] = new PointF();
                points[i / 2].X = (float)xyArray[i];
                points[i / 2].Y = (float)xyArray[i + 1];
            }

            double minX = xyArray[0];
            double maxX = xyArray[0];
            double minY = xyArray[1];
            double maxY = xyArray[1];

            for (int i = 0; i < xyArray.Length; i += 2)
            {
                double x = xyArray[i];
                double y = xyArray[i + 1];

                if (x < minX) minX = x;
                if (x > maxX) maxX = x;

                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }

            double width = maxX - minX;
            double height = maxY - minY;

            double pinX = 0;
            double pinY = 0;

            return DrawPolyline(pinX, pinY, width, height, points);
        }

       
        /// <summary>
        /// The process of drawing polyline.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape</param>
        /// <param name="height">Specifies the height of the shape</param>
        /// <param name="points">Specifies the points of the polyline</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>

        public
        long DrawPolyline(double pinX, double pinY,
          double width, double height, PointF[] points)
        {
            Shape newShape = new Shape();
            newShape.Diagram = this.GetDiagram();
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);

            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }

            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddPolyLineTo(newShape, points);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);

            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }


        /// <summary>
        /// The process of drawing bezier.
        /// The length of points should be equal or greater than 3.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape</param>
        /// <param name="height">Specifies the height of the shape</param>
        /// <param name="points">Specifies the points of the bezier</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public
        long DrawBezier(double pinX, double pinY,
          double width, double height, PointF[] points)
        {
            if (points.Length <3)
                Except.DiagramException(Resource.GetString("The length of points should larger than 3"));
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape newShape = new Shape();
            newShape.Diagram = this.GetDiagram();
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);

            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }
            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddBezier(newShape, points);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);


            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }

        /// <summary>
        /// The process of drawing spline.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape</param>
        /// <param name="height">Specifies the height of the shape</param>
        /// <param name="points">Specifies the points of the spline</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public
        long DrawSpline(double pinX, double pinY,
          double width, double height, PointF[] points)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            Shape newShape = new Shape();
            newShape.Diagram = this.GetDiagram();
            if (pinX != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinX.Value = pinX;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinX);
            }
            if (pinY != ShareConst.DoubleDefault)
            {
                newShape.XForm.PinY.Value = pinY;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.PinY);
            }
            if (width != ShareConst.DoubleDefault)
            {
                newShape.XForm.Width.Value = width;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Width);

            }
            if (height != ShareConst.DoubleDefault)
            {
                newShape.XForm.Height.Value = height;
                FormulasHelper.SetEmptyFormulas(newShape.XForm.Height);
            }
            newShape.Type = TypeValue.Shape;
            newShape.ID = this.GetNextShapeId();
            if (newShape.Diagram != null)
            {
                StyleSheet style = newShape.Diagram.StyleSheets.GetStyleSheet("No Style");
                newShape.LineStyle = style;
                newShape.TextStyle = style;
                newShape.FillStyle = style;
            }
            if (newShape.NameU.Length == 0)
            {
                newShape.NameU = newShape.ID.ToString();
            }

            this.CreateShapeXFormIfNeed(newShape);

            this.Shapes.Add(newShape);


            GeomsHelper.AddSpline(newShape, points);

            VariablesKeeper variables = new VariablesKeeper(newShape);

            GeomsHelper.SetShapePositionF(newShape, variables);
            variables.AddShapeRecords(newShape);

            FormulasHelper.SetEmptyFormulas(newShape.Event);

            return newShape.ID;
        }


        #endregion Public methods

        #region Private methods

        private void Init()
        {
            m_PageSheet = new PageSheet(Node);
            m_Shapes = m_PageSheet.Shapes;
            m_Connects = new ConnectCollection(Node);

            DiagramMaker.FillPageDefaultValue(this);

            this.m_NameU = "Page NameU";
        }
        
        

#region Add Shape

        private void CreateShapeXFormIfNeed(Shape newShape)
        {
            if (newShape.XForm.IsDefault)
            {
                newShape.XForm = (XForm)newShape.MasterShape.XForm.Clone();
                FormulasHelper.SetInheritedFormulas(newShape.XForm);
            }
            else
            {
                if (newShape.MasterShape != null)
                {                  
                    newShape.XForm.Width.Value = newShape.XForm.Width.IsDefault
                       ? newShape.MasterShape.XForm.Width.Value : newShape.XForm.Width.Value;
                    newShape.XForm.Height.Value = newShape.XForm.Height.IsDefault
                        ? newShape.MasterShape.XForm.Height.Value : newShape.XForm.Height.Value;
                    newShape.XForm.PinX.Value = newShape.XForm.PinX.IsDefault
                        ? newShape.MasterShape.XForm.PinX.Value : newShape.XForm.PinX.Value;
                    newShape.XForm.PinY.Value = newShape.XForm.PinY.IsDefault
                        ? newShape.MasterShape.XForm.PinY.Value : newShape.XForm.PinY.Value;
                    newShape.XForm.LocPinX.Value = newShape.XForm.LocPinX.IsDefault
                        ? newShape.MasterShape.XForm.LocPinX.Value : newShape.XForm.LocPinX.Value;
                    newShape.XForm.LocPinY.Value = newShape.XForm.LocPinY.IsDefault
                        ? newShape.MasterShape.XForm.LocPinY.Value : newShape.XForm.LocPinY.Value;
                    newShape.XForm.Angle.Value = newShape.XForm.Angle.IsDefault
                        ? newShape.MasterShape.XForm.Angle.Value : newShape.XForm.Angle.Value;
                    newShape.XForm.FlipX.Value = newShape.XForm.FlipX.IsDefault
                        ? newShape.MasterShape.XForm.FlipX.Value : newShape.XForm.FlipX.Value;
                    newShape.XForm.FlipY.Value = newShape.XForm.FlipY.IsDefault
                        ? newShape.MasterShape.XForm.FlipY.Value : newShape.XForm.FlipY.Value;
                }
            }
        }

        /// <summary>
        /// The process of adding shape.
        /// </summary>
        /// <param name="newShape"></param>
        /// <param name="master"></param>
        /// <param name="isCalculate"></param>
        /// <returns></returns>
        private long AddShape(Shape newShape, Master master,bool isCalculate)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);

            newShape.Diagram = this.GetDiagram();
            newShape.Master = master;

            VariablesKeeper variables = null;
            if (!(master.Shapes.Count > 10 && master.Shapes[0].Type == TypeValue.Shape))
            {
                newShape.MasterShape = master.Shapes[0];
                newShape.Type = master.Shapes[0].Type;
            }
            newShape.ID = this.GetNextShapeId();
            if(master.PageSheet.Layers.Count >0)
            {
                foreach (Layer l in master.PageSheet.Layers)
                {
                    Layer layer = new Layer(this.PageSheet.Node);
                    layer.Copy(l);
                    this.PageSheet.Layers.Add(layer);
                 }
            }
            if (newShape.NameU.Length == 0)
            {
                if(this.Shapes.GetShapeIncludingChild(master.NameU)== null)
                {
                    newShape.NameU = master.NameU;
                }
                else
                {
                    newShape.NameU = String.Format("{0}.{1}", master.NameU, newShape.ID.ToString());
                }
            }
            else 
            {
                if (this.Shapes.GetShapeIncludingChild(newShape.NameU) != null)
                {
                    newShape.NameU = String.Format("{0}.{1}", newShape.NameU, newShape.ID.ToString());
                }
                if (this.Shapes.GetShapeIncludingChild(newShape.Name) != null)
                {
                    newShape.Name = String.Format("{0}.{1}", newShape.Name, newShape.ID.ToString());
                }
            }


                this.CreateShapeXFormIfNeed(newShape);

            if (newShape.XForm1D.IsDefault)
            {
                if (newShape.MasterShape!= null && newShape.MasterShape.OneD)
                {
                    if (newShape.XForm.Angle.Value == 0)
                    {
                        newShape.XForm1D.BeginX.Value = newShape.XForm.PinX.Value - newShape.XForm.Width.Value / 2;
                        newShape.XForm1D.BeginY.Value = newShape.XForm.PinY.Value;
                        newShape.XForm1D.EndX.Value = newShape.XForm.PinX.Value + newShape.XForm.Width.Value / 2;
                        newShape.XForm1D.EndY.Value = newShape.XForm.PinY.Value;
                        FormulasHelper.SetEmptyFormulas(newShape.XForm1D);
                    }
                    else
                    {
                        newShape.XForm1D.BeginX.Value = newShape.XForm.PinX.Value;
                        newShape.XForm1D.BeginY.Value = newShape.XForm.PinY.Value + newShape.XForm.Width.Value / 2;
                        newShape.XForm1D.EndX.Value = newShape.XForm.PinX.Value + newShape.XForm.Height.Value / 2;
                        newShape.XForm1D.EndY.Value = newShape.XForm.PinY.Value - newShape.XForm.LocPinX.Value;
                        FormulasHelper.SetEmptyFormulas(newShape.XForm1D);
                    }
                }
                else
                {
                    if (newShape.MasterShape != null && master.Shapes!=null && master.Shapes[0].XForm1D!=null && !master.Shapes[0].XForm1D.IsDefault)
                    {
                        newShape.XForm1D = (XForm1D)master.Shapes[0].XForm1D.Clone();
                        FormulasHelper.SetInheritedFormulas(newShape.XForm1D);
                    }
                    if (newShape.MasterShape != null && master.Shapes != null && master.Shapes[0].Type == TypeValue.Shape && master.Shapes[0].XForm!=null && master.Shapes[0].XForm.Width.Ufe.IsDefault)
                    {
                        FormulasHelper.SetEmptyFormulas(newShape.XForm);
                    }
                    if (master.Shapes != null)
                    {
                        newShape.XForm.LocPinX.Ufe.F = master.Shapes[0].XForm.LocPinX.Ufe.F;
                        newShape.XForm.LocPinY.Ufe.F = master.Shapes[0].XForm.LocPinY.Ufe.F;
                    }
                }
            }
            this.Shapes.Add(newShape);
            this.CreateShapeControls(newShape.Controls, master.Shapes[0].Controls);
            if (isCalculate)
            {
                variables = new VariablesKeeper(newShape);
                new ShapeManipulationHelper(newShape).RecalculateControls(newShape, variables);

                if (master.Shapes.Count == 1 &&
       ((newShape.XForm.Width.Value != master.Shapes[0].XForm.Width.Value) ||
       (newShape.XForm.Height.Value != master.Shapes[0].XForm.Height.Value)))
                {
                    GeomsHelper.SetShapePositionF(newShape, variables);
                    variables.AddShapeRecords(newShape);
                    GeomsHelper.CreateShapeGeomsF(newShape, variables, false);
                }
                GeomsHelper.CreateShapeConnectionsF(newShape, variables);
            }
            this.CreateShapeScratchs(newShape.Scratchs, master.Shapes[0].Scratchs);

           
            if ((PageSheet.PageLayout.ResizePage.Value == BOOL.True
                ||
                !(PageSheet.PageProps.DrawingResizeType.Value == DrawingResizeTypeValue.NotAutomatically
                && PageSheet.PageProps.DrawingSizeType.Value == DrawingSizeTypeValue.Standard))
                &&
            (newShape.XForm.Width.Value > this.PageSheet.PageProps.PageWidth.Value
                || newShape.XForm.Height.Value > this.PageSheet.PageProps.PageHeight.Value))
            {
                if (newShape.XForm.Width.Value > this.PageSheet.PageProps.PageWidth.Value * 2
                    || newShape.XForm.Height.Value > this.PageSheet.PageProps.PageHeight.Value * 2)
                {
                    PageSheet.PageProps.PageWidth.Value *= 10;
                    PageSheet.PageProps.PageHeight.Value *= 10;
                }
            }


            if (newShape.MasterShape != null && master.Shapes[0].Event != null)
            {
                newShape.Event = (Event)master.Shapes[0].Event.Clone();
                FormulasHelper.SetEmptyFormulas(newShape.Event);

                FormulasHelper.SetInheritedFormulas(newShape.Event.EventDblClick);
            }
            if (newShape.MasterShape != null && master.Shapes[0].LayerMem != null)
            { 
                newShape.SetInternalLayerMem((LayerMem)master.Shapes[0].LayerMem.Clone());
                FormulasHelper.SetEmptyFormulas(newShape.LayerMem);
            }
            if (master.Shapes.Count ==1)
            {
                if (newShape.Shapes!=null && master.Shapes[0].Shapes!= null && newShape.Shapes.Count == master.Shapes[0].Shapes.Count)
                    newShape.Shapes.Clear();
                this.CreateChildShapesCollection(master.Shapes[0].Shapes,
                newShape, master,variables);
            }
            else
            {
                newShape.Type = TypeValue.Group;
                this.CreateChildShapesCollection(master.Shapes,
                newShape, master,variables);
            }
            if (isCalculate)
            {
                if (variables.Values["Width"] != null)
                {
                    variables.AddOrRewriteRecord(FormulaConst.Variables.Width, newShape.XForm.Width.Value);
                    if (!newShape.HasText)
                        variables.AddOrRewriteRecord(FormulaConst.Variables.TxtWidth, (double)0);
                }
                if (variables.Values["Height"] != null)
                {
                    variables.AddOrRewriteRecord(FormulaConst.Variables.Height, newShape.XForm.Height.Value);
                    if (!newShape.HasText)
                        variables.AddOrRewriteRecord(FormulaConst.Variables.TxtHeight, (double)0);
                }
                if (newShape.MasterShape != null && (newShape.Users == null || newShape.Users.Count == 0))
                {
                    new ShapeManipulationHelper(newShape).RecalculateUsers(newShape, variables);
                    variables = new VariablesKeeper(newShape);
                    variables.Update();
                    new ShapeManipulationHelper(newShape).RecalculateConnections(newShape, variables);
                    new ShapeManipulationHelper(newShape).RecalculateUsers(newShape, variables);
                    variables.Update();
                }

                if (newShape.Shapes != null)
                {
                    for (int j = newShape.Shapes.Count - 1; j >= 0; j--)
                    {
                        Shape shape = newShape.Shapes[j];
                        VariablesKeeper child = new VariablesKeeper(shape);
                    }
                }

                if (newShape.MasterShape != null && newShape.MasterShape.TextXForm != null && !newShape.MasterShape.TextXForm.IsDefault)
                {
                    GeomsHelper.CreateShapeTextXFormF(newShape, variables);
                }
            }
            return newShape.ID;
        }

        private void CreateShapeControls(ControlCollection newControls, 
            ControlCollection sourceControls)
        {
            if (sourceControls == null)
                return;
            foreach (Control item in sourceControls)
            {
                Control newControl = (Control)item.Clone();
                newControl.ID = newControls.Add(newControl) + 1;
            }
        }

        private void CreateShapeUsers(UserCollection newUsers,
            UserCollection sourceUsers)
        {
            if (sourceUsers == null)
                return;
            foreach (User item in sourceUsers)
            {
                User newUser = (User)item.Clone();
                newUser.ID = newUsers.Add(newUser) + 1;
                FormulasHelper.SetInheritedFormulas(newUser);
            }
        }

        private void CreateShapeScratchs(ScratchCollection newScratchs,
            ScratchCollection sourceScratchs)
        {
            if (sourceScratchs == null)
                return;
            foreach (Scratch item in sourceScratchs)
            {
                Scratch newScratch = (Scratch)item.Clone();
                newScratch.IX = newScratchs.Add(newScratch) + 1;
            }
        }

        internal bool CheckShapeHasHyperlink(Shape shape)
        {
            bool result = false;
            if (shape.Hyperlinks!=null && shape.Hyperlinks.Count > 0)
            {
                result = true;
            }
            else
            {
                if (shape.Shapes != null)
                {
                    foreach (Shape child in shape.Shapes)
                    {
                        if (CheckShapeHasHyperlink(child))
                        {
                            return true;
                        }
                    }
                }
            }
            return result;
        }
        internal bool HasHyperlink()
        {
            bool result = false;
            foreach (Shape shape in this.Shapes)
            {
               result =  CheckShapeHasHyperlink(shape);
               if (result)
               {
                   return true;
               }
            }
            return result;
        }

        
        internal  long GetNextShapeId()
        {
            //Get the next shape ID
            long nextID = 0;

            if (this.Shapes != null)
            {
                foreach (Shape shape in this.Shapes)
                {
                    long temp = GetMaxShapeID(shape);
                    if (temp > nextID)
                        nextID = temp;
                }
                nextID++;
            }

            return nextID;
        }
        
        private static long GetMaxShapeID(Shape shape)
        {
            long max = shape.ID;
            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    if (child.Del != BOOL.True)
                    {
                        long temp = GetMaxShapeID(child);
                        if (temp > max)
                            max = temp;
                    }
                }
            }
            return max;
        }
        private long GetNextShapeIdRecvursively(Shape shape)
        {
            long result;
            if (shape.Shapes==null || shape.Shapes.Count == 0)
            {
                if (shape.ID >= 4294967295)
                {
                    result = shape.ID -4294967295 + 1;
                }
                else
                {
                    result = shape.ID + 1;
                }
            }
            else
            {
                result = GetNextShapeIdRecvursively(
                    shape.Shapes[shape.Shapes.Count - 1]);
            }
            return result;
        }

        private Master GetMaster(string masterName)
        {
            Diagram diagram = this.GetDiagram();
            Master master = diagram.Masters.GetMasterByName(masterName);
            if (master == null)
                Except.DiagramException(Resource.GetString("masternotpresenterr", masterName));
            return master;
        }

        internal Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent.Parent;
            return (Diagram)diagramNode.Obj;
        }

        private void CreateChildShapesCollection(ShapeCollection sourceCollection,
            Shape parent, Master master, VariablesKeeper variables)
        {
            if (sourceCollection == null)
                return;
            ShapeCollection targetCollection = parent.Shapes;
            foreach (Shape childMasterShape in sourceCollection)
            {
                Shape newChildShape = new Shape();
                if (childMasterShape.XForm != null)
                {
                    newChildShape.XForm = (XForm)childMasterShape.XForm.Clone();
                    FormulasHelper.SetInheritedFormulas(newChildShape.XForm);
                }
                if (childMasterShape.XForm1D != null)
                {
                    newChildShape.XForm1D = (XForm1D)childMasterShape.XForm1D.Clone();
                    FormulasHelper.SetInheritedFormulas(newChildShape.XForm1D);
                }
                newChildShape.NameU = childMasterShape.NameU;
                newChildShape.Name = childMasterShape.Name;
                newChildShape.Diagram = m_Diagram;

                newChildShape.Page = this;


                newChildShape.MasterShape = childMasterShape;
                newChildShape.Type = childMasterShape.Type;
                newChildShape.ID = this.GetNextShapeId();
                targetCollection.Add(newChildShape);

                if (newChildShape.ParentShape != null
                    && newChildShape.ParentShape.Type == TypeValue.Group
                     )
                {

                    if (!childMasterShape.OneD)
                    {
                        if(childMasterShape.XForm.PinX.Ufe.IsDefault || childMasterShape.XForm.PinX.Ufe.F.Length == 0)
                        {
                            if (childMasterShape.ParentShape == null)
                            {
                                newChildShape.XForm.PinX.Ufe.F = "Sheet." + MiscUtils.LongToString(newChildShape.ParentShape.ID) + "!Width*" + MiscUtils.DoubleToString(newChildShape.XForm.PinX.Value / newChildShape.ParentShape.XForm.Width.Value);
                            }
                            else
                            {
                                FormulasHelper.SetEmptyFormulas(newChildShape.XForm.PinX);
                            }
                          
                        }
   
                        if (childMasterShape.XForm.PinY.Ufe.IsDefault || childMasterShape.XForm.PinY.Ufe.F.Length == 0)
                        {
                            if (childMasterShape.ParentShape == null)
                            {
                                newChildShape.XForm.PinY.Ufe.F = "Sheet." + MiscUtils.LongToString(newChildShape.ParentShape.ID) + "!Height*" + MiscUtils.DoubleToString(newChildShape.XForm.PinY.Value / newChildShape.ParentShape.XForm.Height.Value);
                            }
                            else
                            {
                                FormulasHelper.SetEmptyFormulas(newChildShape.XForm.PinY);
                            }
                        }
 
                        if (childMasterShape.XForm.Width.Ufe.IsDefault || childMasterShape.XForm.Width.Ufe.F.Length == 0)
                        {
                            if (childMasterShape.ParentShape == null)
                            {
                                newChildShape.XForm.Width.Ufe.F = "Sheet." + MiscUtils.LongToString(newChildShape.ParentShape.ID) + "!Width*" + MiscUtils.DoubleToString(newChildShape.XForm.Width.Value / newChildShape.ParentShape.XForm.Width.Value);
                            }
                            else
                            {
                                FormulasHelper.SetEmptyFormulas(newChildShape.XForm.Width);
                            }
                        }
                        if (childMasterShape.XForm.Height.Ufe.IsDefault || childMasterShape.XForm.Height.Ufe.F.Length == 0)
                        {
                            if (childMasterShape.ParentShape == null)
                            {
                                newChildShape.XForm.Height.Ufe.F = "Sheet." + MiscUtils.LongToString(newChildShape.ParentShape.ID) + "!Height*" + MiscUtils.DoubleToString(newChildShape.XForm.Height.Value / newChildShape.ParentShape.XForm.Height.Value);
                            }
                            else
                            {
                                FormulasHelper.SetEmptyFormulas(newChildShape.XForm.Height);
                            }
                        }
                    }
                }
  

                this.CreateShapeControls(newChildShape.Controls, childMasterShape.Controls);
                this.CreateShapeUsers(newChildShape.Users, childMasterShape.Users);
                this.CreateShapeScratchs(newChildShape.Scratchs, childMasterShape.Scratchs);

                if (variables != null)
                {
                    new ShapeManipulationHelper(newChildShape).RecalculateControls(newChildShape, variables);

                    variables.AddShapeRecords(newChildShape);
                    GeomsHelper.CreateShapeXFormF(newChildShape, variables);
                    GeomsHelper.CreateShapeControlsF(newChildShape, variables);
                    variables.AddShapeRecords(newChildShape);
                    GeomsHelper.CreateShapeGeomsF(newChildShape, variables, false);
                }
                if (childMasterShape.Event != null)
                {
                    newChildShape.Event = (Event)childMasterShape.Event.Clone();
                    FormulasHelper.SetEmptyFormulas(newChildShape.Event);

                    //must set dblclick to inh net51161
                    FormulasHelper.SetInheritedFormulas(newChildShape.Event.EventDblClick);
                }

                if (childMasterShape.LayerMem != null)
                {
                    newChildShape.SetInternalLayerMem((LayerMem)childMasterShape.LayerMem.Clone());
                    FormulasHelper.SetEmptyFormulas(newChildShape.LayerMem);
                }


                if (childMasterShape.Shapes != null)
                {
                    this.CreateChildShapesCollection(childMasterShape.Shapes,
                    newChildShape, master, variables);
                }
            }
        }

#endregion Add Shape

#endregion

#region Internal Class

        internal class PageNode : Node
        {
#region Private fields
            private Page m_obj;
#endregion

#region Public Constructors
            internal PageNode(Page obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PageNode(Page obj)
                : this(obj, null)
            {
            }
#endregion

#region Public Properties
            internal override bool IsDefault
            {
                get { return Obj.IsDefault; }
            }

            internal Page Obj
            {
                get { return m_obj; }
            }

#endregion

#region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, Obj.ID);
            }
#endregion
        }
#endregion
	}
}
