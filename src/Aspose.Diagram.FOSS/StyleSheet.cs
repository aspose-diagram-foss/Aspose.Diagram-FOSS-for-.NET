using System;

namespace Aspose.Diagram
{
	/// <summary>
    /// Represents a style defined in a document.
	/// </summary>
    public class StyleSheet
	{
		#region Private fields
        private int m_ID = ShareConst.IntDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_LineStyle_ = ShareConst.IntDefault_;
        private int m_FillStyle_ = ShareConst.IntDefault_;
        private int m_TextStyle_ = ShareConst.IntDefault_;
        private StyleSheet m_LineStyle;
        private StyleSheet m_FillStyle;
        private StyleSheet m_TextStyle;
        private Node m_Node;

        private Line m_Line;
        private Fill m_Fill;
        private Event m_Event;
        private LayerMem m_LayerMem;
        private StyleProp m_StyleProp;
        private TextBlock m_TextBlock;
        private Protection m_Protection;
        private Help m_Help;
        private Misc m_Misc;
        private RulerGrid m_RulerGrid;
        private Image m_Image;
        private Group m_Group;
        private Layout m_Layout;
        private PageLayout m_PageLayout;
        private PrintProps m_PrintProps;
        private PageProps m_PageProps;
        private CharCollection m_Chars;
        private ParaCollection m_Paras;
        private TabsCollection m_TabsCollection;
        private ConnectionCollection m_Connections;
        private ConnectionABCDCollection m_ConnectionABCDs;
	    private Foreign m_Foreign;
        private ForeignData m_ForeignData;

        private ThemeProps m_ThemeProps;

		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
		public StyleSheet() : this(null)
		{
		}

        internal StyleSheet(Node parent)
        {
            m_Node = new StyleSheetNode(this, parent);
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
            get { return StyleSheetConst.StyleSheet; }
        }
        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ID == ShareConst.IntDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_LineStyle_ == ShareConst.IntDefault_ &&
                       m_FillStyle_ == ShareConst.IntDefault_ &&
                       m_TextStyle_ == ShareConst.IntDefault_ &&
                       m_Line.IsDefault &&
                       m_Fill.IsDefault &&
                       m_Event.IsDefault &&
                       m_LayerMem.IsDefault &&
                       m_StyleProp.IsDefault &&
                       m_TextBlock.IsDefault &&
                       m_Protection.IsDefault &&
                       m_Help.IsDefault &&
                       m_Misc.IsDefault &&
                       m_RulerGrid.IsDefault &&
                       m_Image.IsDefault &&
                       m_Group.IsDefault &&
                       m_Layout.IsDefault &&
                       m_PageLayout.IsDefault &&
                       m_PrintProps.IsDefault &&
                       m_Chars.IsDefault &&
                       m_Paras.IsDefault &&
                       m_TabsCollection.IsDefault &&
                       m_Connections.IsDefault &&
                       m_ConnectionABCDs.IsDefault &&
                       m_Foreign.IsDefault &&
                       m_ForeignData.IsDefault;
            }
        }

        internal Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent.Parent;
            return (Diagram)diagramNode.Obj;
        }

        /// <summary>
        /// The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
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
        /// The ID of the StyleSheet element from which this style inherits line formatting.
        /// </summary>
        internal int LineStyle_
        {
            get { return m_LineStyle_; }
            set { m_LineStyle_ = value; }
        }


        /// <summary>
        /// The ID of the StyleSheet element from which this style inherits fill formatting.
        /// </summary>
        internal int FillStyle_
        {
            get { return m_FillStyle_; }
            set { m_FillStyle_ = value; }
        }

        /// <summary>
        ///  The ID of the StyleSheet element from which this style inherits text formatting.
        /// </summary>
        internal int TextStyle_
        {
            get { return m_TextStyle_; }
            set { m_TextStyle_ = value; }
        }

        /// <summary>
        /// StyleSheet element from which this style inherits line formatting.
        /// </summary>
        public StyleSheet LineStyle
        {
            get { return m_LineStyle; }
            set { m_LineStyle = value; }
        }

        /// <summary>
        /// StyleSheet element from which this style inherits fill formatting.
        /// </summary>
        public StyleSheet FillStyle
        {
            get { return m_FillStyle; }
            set { m_FillStyle = value; }
        }

        /// <summary>
        ///  StyleSheet element from which this style inherits text formatting.
        /// </summary>
        public StyleSheet TextStyle
        {
            get { return m_TextStyle; }
            set { m_TextStyle = value; }
        }



            /// <summary>
        /// Contains elements that control line attributes for a shape, such as pattern, weight, and color. These elements determine whether the line ends are formatted (for example, with an arrowhead), the size of line end formats, radius of the rounding circle applied to the line, and line cap style (round or square).
        /// </summary>
        public Line Line
        {
            get { return m_Line; }
        }
        /// <summary>
        /// Contains the current fill formatting values for the shape and the shape's drop shadow, including pattern, foreground color, and background color.
        /// </summary>
        public Fill Fill
        {
            get { return m_Fill; }
        }

        /// <summary>
        /// Contains elements that specify formulas that control shape events.
        /// </summary>
        public Event Event
        {
            get { return m_Event; }
        }

        /// <summary>
        /// Contains the LayerMember element, which specifies each layer to which the shape is assigned.
        /// </summary>
        internal LayerMem LayerMem
        {
            get { return m_LayerMem; }
        }
        /// <summary>
        /// Contains elements that control style behavior, such as whether a style includes text, line, and fill attributes.
        /// </summary>
        public StyleProp StyleProp
        {
            get { return m_StyleProp; }
        }

        /// <summary>
        /// Contains elements that specify the alignment, margins, and default tab stop positions of text in a shape's text block.
        /// </summary>
        public TextBlock TextBlock
        {
            get { return m_TextBlock; }
        }

        /// <summary>
        ///Locking helps prevent inadvertent changes to the shape but does not prevent Microsoft Visio from resetting values in other circumstances. It also does not protect against changes made in the ShapeSheet window.
        /// </summary>
        public Protection Protection
        {
            get { return m_Protection; }
        }
        /// <summary>
        /// Contains elements specifying the Shape element's Help file topic and copyright information.
        /// </summary>
        public Help Help
        {
            get { return m_Help; }
        }
        /// <summary>
        /// Contains elements specifying the Shape element's Help file topic and copyright information.
        /// </summary>
        public Misc Misc
        {
            get { return m_Misc; }
        }
        /// <summary>
        /// Contains elements that specify the settings of the page's rulers and grid.
        /// </summary>
        public RulerGrid RulerGrid
        {
            get { return m_RulerGrid; }
        }

        /// <summary>
        /// Contains the gamma, brightness, contrast, blur, sharpen, denoise, and transparency values for a bitmap.
        /// </summary>
        public Image Image
        {
            get { return m_Image; }
        }
        /// <summary>
        /// Contains elements that control how you add shapes to a group, move members of a group, and select groups.
        /// </summary>
        public Group Group
        {
            get { return m_Group; }
        }
        /// <summary>
        /// Contains elements that control shape placement and connector routing settings.
        /// </summary>
        public Layout Layout
        {
            get { return m_Layout; }
        }
        /// <summary>
        /// Contains Diagram that control the page layout settings for shapes and connectors, such as spacing between all shapes on the page, spacing between all connectors on the page, and routing style for all connectors on the page.
        /// </summary>
        public PageLayout PageLayout
        {
            get { return m_PageLayout; }
        }

        /// <summary>
        /// Contains elements that control how the drawing page is formatted (appears) on the printer page.
        /// </summary>
        internal PrintProps PrintProps
        {
            get { return m_PrintProps; }
        }

        /// <summary>
        /// Contains Diagram that control page attributes, such as the page width, height, and scale.
        /// </summary>
        internal PageProps PageProps
        {
            get { return m_PageProps; }
        }
        /// <summary>
        /// Contains a collection of Char elements.
        /// </summary>
        public CharCollection Chars
        {
            get { return m_Chars; }
        }
        /// <summary>
        /// Contains a collection of Para elements.
        /// </summary>
        public ParaCollection Paras
        {
            get { return m_Paras; }
        }
        /// <summary>
        /// Contains a collection of Tab elements.
        /// </summary>
        public TabsCollection TabsCollection
        {
            get { return m_TabsCollection; }

        }
        /// <summary>
        /// Contains a collection of Connection elements.
        /// </summary>
        public ConnectionCollection Connections
        {
            get { return m_Connections; }
        }
        /// <summary>
        /// Contains a collection of ConnectionABCD elements.
        /// </summary>
        public ConnectionABCDCollection ConnectionABCDs
        {
            get { return m_ConnectionABCDs; }
        }

        /// <summary>
        /// Contains elements specifying the width and height of an object from another program used in a Microsoft Visio document. Also includes elements specifying the distance the object's image is offset within its borders.
        /// </summary>
        public Foreign Foreign
        {
            get { return m_Foreign; }
        }
              
        /// <summary>
        /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
        /// </summary>
        public ForeignData ForeignData
        {
            get { return m_ForeignData; }
        }

        internal ThemeProps ThemeProps
        {
            get { return m_ThemeProps; }
        }

        
        
        #endregion

        #region Private methods
        private void Init()
        {
            m_Line = new Line(Node);
            m_Fill = new Fill(Node);
            m_Event = new Event(Node);
            m_LayerMem = new LayerMem(Node);
            m_StyleProp = new StyleProp(Node);
            m_TextBlock = new TextBlock(Node);
            m_Protection = new Protection(Node);
            m_Help = new Help(Node);
            m_Misc = new Misc(Node);
            m_RulerGrid = new RulerGrid(Node);
            m_Image = new Image(Node);
            m_Group = new Group(Node);
            m_Layout = new Layout(Node);
            m_PageLayout = new PageLayout(Node);
            m_PrintProps = new PrintProps(Node);
            m_PageProps = new PageProps(Node);
            m_Chars = new CharCollection(Node);
            m_Paras = new ParaCollection(Node);
            m_TabsCollection = new TabsCollection(Node);
            m_Connections = new ConnectionCollection(Node);
            m_ConnectionABCDs = new ConnectionABCDCollection(Node);
            m_Foreign = new Foreign(Node);
            m_ForeignData = new ForeignData(Node);
            m_ThemeProps = new ThemeProps(Node);

        }
        #endregion

        #region Internal Class

        internal class StyleSheetNode : Node
        {
            #region Private fields
            private StyleSheet m_obj;
            #endregion

            #region Public Constructors
            internal StyleSheetNode(StyleSheet obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal StyleSheetNode(StyleSheet obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }

            internal StyleSheet Obj
            {
                get { return m_obj; }
            }

            #endregion

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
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
            StyleSheet copy = new StyleSheet();
            copy.FillStyle = new StyleSheet();
            if (FillStyle != null)
            {
                copy.FillStyle.ID = this.FillStyle.ID;
                //for memory 
                //copy.FillStyle = (StyleSheet)this.FillStyle.Clone();
            }
            copy.LineStyle = new StyleSheet();
            if (LineStyle != null)
            {
                copy.LineStyle.ID = this.LineStyle.ID;
                //copy.LineStyle = (StyleSheet)this.LineStyle.Clone();
            }
            copy.TextStyle = new StyleSheet();
            if (TextStyle != null)
            {
                copy.TextStyle.ID = this.TextStyle.ID;
                //copy.TextStyle = (StyleSheet)this.TextStyle.Clone();
            }
            copy.ID = this.ID;
            if (!Line.IsDefault)
            {
                copy.m_Line = new Line(Node);
                copy.m_Line = (Line)this.Line.Clone();
            }
            if (!Fill.IsDefault)
            {
                copy.m_Fill = new Fill(Node);
                copy.m_Fill = (Fill)this.Fill.Clone();
            }
            if (Chars.Count >0)
            {
                copy.m_Chars = new CharCollection(Node);
                foreach (Char ch in this.Chars)
                {
                    copy.m_Chars.Add((Char)ch.Clone());
                }
            }
            if (!m_ThemeProps.IsDefault)
            {
                copy.m_ThemeProps = new ThemeProps(Node);
                copy.m_ThemeProps = (ThemeProps)this.m_ThemeProps.Clone();
            }
            if (!m_TextBlock.IsDefault)
            {
                copy.m_TextBlock = new TextBlock(Node);
                copy.m_TextBlock = (TextBlock)this.m_TextBlock.Clone();
            }

            if (Paras.Count > 0)
            {
                copy.m_Paras = new ParaCollection(Node);
                foreach (Para pa in this.Paras)
                {
                    copy.m_Paras.Add((Para)pa.Clone());
                }
            }



            return copy;
        }

        #endregion
	}
}
