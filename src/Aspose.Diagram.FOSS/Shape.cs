using System;
using System.Collections;
using System.Text;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Themes;
using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.Pal;
using System.Text.RegularExpressions;

namespace Aspose.Diagram
{

	/// <summary>
    /// Contains elements that define a shape in a Master, Page, or group shape element.
	/// </summary>
    public class Shape
    {
        #region Private Fields
        private long m_Id = ShareConst.LongDefault;
        private BOOL m_Del = ShareConst.BoolDefault;
	    private Diagram m_Diagram;
        private Page m_Page;
        private Page m_CurrentPage;
        private Shape m_ParentShape;
        private Shape m_MasterShape;
        private Master m_Master;
	    private Guid m_UniqueID = Guid.Empty;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;       
	    private TypeValue m_Type = TypeValue.Undefined;
        private StyleSheet m_LineStyle;
        private StyleSheet m_FillStyle;
        private StyleSheet m_TextStyle;	    
        private Node m_Node;

        private ShapeCollection m_Shapes;
        private ShapeCollection m_KeepGroupShapes;
        private Text m_Text;
        private XForm m_XForm;
        private Line m_Line;
        private Fill m_Fill;


        private XForm1D m_XForm1D;
        private Event m_Event;
        private LayerMem m_LayerMem;
        private Foreign m_Foreign;
        private TextBlock m_TextBlock;
        private TextXForm m_TextXForm;
        private Align m_Align;
        private Protection m_Protection;
        private Help m_Help;
        private Misc m_Misc;
        private Image m_Image;
        private Group m_Group;
        private Layout m_Layout;
        private CharCollection m_Chars;
        private ParaCollection m_Paras;
        private TabsCollection m_TabsCollection;
        private ScratchCollection m_Scratchs;
        private ConnectionCollection m_Connections;
        private ConnectionABCDCollection m_ConnectionABCDs;
        private FieldCollection m_Fields;
        private ControlCollection m_Controls;
        private GeomCollection m_Geoms;
        private ActCollection m_Acts;
        private UserCollection m_Users;
        private PropCollection m_Props;
        private HyperlinkCollection m_Hyperlinks;
        private SmartTagDefCollection m_SmartTagDefs;
        private string m_Data1 = ShareConst.Empty;
        private string m_Data2 = ShareConst.Empty;
        private string m_Data3 = ShareConst.Empty;
        private string m_ClippingPath = ShareConst.Empty;
        private ForeignData m_ForeignData;

        private ThemeProps m_ThemeProps;

        private bool m_hasText = false;

        #endregion

        #region Public Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Shape() : this(null)
		{
		}
        internal Shape(bool init) : this(null,init)
        {

        }
        internal Shape(Node parent,bool init)
        {
            m_Node = new ShapeNode(this, parent);
            //Init();

        }
        internal Shape(Node parent)
        {
            m_Node = new ShapeNode(this, parent);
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
            get { return ShapeConst.Shape; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.LongDefault &&
                m_Del == ShareConst.BoolDefault &&
                m_MasterShape == null &&
                m_UniqueID == Guid.Empty &&
                m_Name == ShareConst.Empty &&
                m_NameU == ShareConst.Empty &&
                m_Master == null &&
                m_Type == TypeValue.Undefined &&
                m_LineStyle == null &&
                m_FillStyle == null &&
                m_TextStyle == null &&
                m_Shapes.IsDefault &&
                m_Text.IsDefault &&
                m_XForm.IsDefault &&
                m_Line.IsDefault &&
                m_Fill.IsDefault &&
                m_XForm1D.IsDefault &&
                m_Event.IsDefault &&
                m_LayerMem.IsDefault &&
                m_Foreign.IsDefault &&
                m_TextBlock.IsDefault &&
                m_TextXForm.IsDefault &&
                m_Align.IsDefault &&
                m_Protection.IsDefault &&
                m_Help.IsDefault &&
                m_Misc.IsDefault &&
                m_Image.IsDefault &&
                m_Group.IsDefault &&
                m_Layout.IsDefault &&
                m_Chars.IsDefault &&
                m_Paras.IsDefault &&
                m_TabsCollection.IsDefault &&
                m_Scratchs.IsDefault &&
                m_Connections.IsDefault &&
                m_ConnectionABCDs.IsDefault &&
                m_Fields.IsDefault &&
                m_Controls.IsDefault &&
                m_Geoms.IsDefault &&
                m_Acts.IsDefault &&
                m_Users.IsDefault &&
                m_Props.IsDefault &&
                m_Hyperlinks.IsDefault &&
                m_SmartTagDefs.IsDefault &&
                m_Data1 == ShareConst.Empty &&
                m_Data2 == ShareConst.Empty &&
                m_Data3 == ShareConst.Empty &&
                m_ForeignData.IsDefault;
            }
        }

        

	    /// <summary>
	    /// The unique ID of the element within its parent element.
	    /// </summary>
	    public long ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }

	    /// <summary>
	    /// A flag indicating whether the element is deleted locally. A value of 1 indicates that the element is deleted locally.
	    /// </summary>
        public BOOL Del
	    {
	        get { return m_Del; }
	        set { m_Del = value; }
	    }

	    /// <summary>
	    /// A GUID (globally unique identifier) assigned to the shape.
	    /// </summary>
	    public Guid UniqueID
	    {
	        get { return m_UniqueID; }
	        set { m_UniqueID = value; }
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
	    /// The type of a shape. It may be one of the following values: Group, Shape, Guide, or Foreign.
	    /// </summary>
	    public TypeValue Type
	    {
	        get { return m_Type; }
	        set { m_Type = value; }
	    }

	    /// <summary>
	    /// StyleSheet from which this shape inherits line formatting
	    /// </summary>
        public StyleSheet LineStyle
	    {
	        get { return m_LineStyle; }
	        set { m_LineStyle = value; }
	    }

	    /// <summary>
	    /// StyleSheet from which this shape inherits fill formatting.
	    /// </summary>
        public StyleSheet FillStyle
	    {
	        get { return m_FillStyle; }
	        set { m_FillStyle = value; }
	    }

	    /// <summary>
	    /// StyleSheet from which this shape inherits text formatting.
	    /// </summary>
        public StyleSheet TextStyle
	    {
	        get { return m_TextStyle; }
	        set { m_TextStyle = value; }
	    }

        /// <summary>
        /// Contains a collection of Shape elements.
        /// </summary>
	    public ShapeCollection Shapes
	    {
	        get 
            {
                if (this.m_Shapes == null)
                    m_Shapes = new ShapeCollection(Node);
                return m_Shapes; 
            }
	    }
        internal void SetInternalShapes(ShapeCollection shapes)
        {
            m_Shapes = shapes;
        }
        /// <summary>
        /// Contains the text of a shape.
        /// </summary>
        public Text Text
        {
            get { return m_Text; }
            set { m_Text = value; }
        }

        /// <summary>
        /// Contains elements specifying general positioning information about a shape.
        /// </summary>
        public XForm XForm
        {
            get { return m_XForm; }
            set { m_XForm = value; }
        }

        /// <summary>
        /// Contains elements that control line attributes for a shape, such as pattern, weight, and color. These elements determine whether the line ends are formatted (for example, with an arrowhead), the size of line end formats, radius of the rounding circle applied to the line, and line cap style (round or square).
        /// </summary>
        public Line Line
        {
            get { return m_Line; }
            //internal set { m_Line = value; }
        }

        internal void SetInternalLine(Line line)
        {
            m_Line = line;
        }
        /// <summary>
        /// Contains the current fill formatting values for the shape and the shape's drop shadow, including pattern, foreground color, and background color.
        /// </summary>
        public Fill Fill
        {
            get
            {
                return this.m_Fill;
            }
        }

      
        
        /// <summary>
        /// Contains x- and y-coordinates of the begin point and end point of a 1-D shape. This element appears for 1-D shapes only.
        /// </summary>
        public XForm1D XForm1D
        {
            get { return m_XForm1D; }
            set { m_XForm1D = value; }
        }
        /// <summary>
        /// Contains elements that specify formulas that control shape events.
        /// </summary>
        public Event Event
        {
            get { return m_Event; }
            set { m_Event = value; }
        }
        /// <summary>
        /// Contains the LayerMember element, which specifies each layer to which the shape is assigned.
        /// </summary>
        public LayerMem LayerMem
        {
            get { return m_LayerMem; }
        }

        internal void SetInternalLayerMem(LayerMem LayerMem)
        {
            m_LayerMem = LayerMem;
        }
        /// <summary>
        /// Contains elements specifying the width and height of an object from another program used in a Microsoft Visio document. Also includes elements specifying the distance the object's image is offset within its borders.
        /// </summary>
        public Foreign Foreign
        {
            get { return m_Foreign; }
        }

        /// <summary>
        /// Contains elements that specify the alignment, margins, and default tab stop positions of text in a shape's text block.
        /// </summary>
        public TextBlock TextBlock
        {
            get { return m_TextBlock; }
        }

        internal void SetInternalTextBlock(TextBlock tb)
        {
            m_TextBlock = tb;
        }
        /// <summary>
        /// Contains elements that specify positioning information about a shape's text block.
        /// </summary>
        public TextXForm TextXForm
        {
            get { return m_TextXForm; }
        }

        /// <summary>
        /// Indicates the alignment of a shape with respect to the guide or guide point to which the shape is glued. The Align element appears only for shapes that are glued to guides or guide points.
        /// </summary>
        public Align Align
        {
            get { return m_Align; }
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
        /// Contains a collection of Char elements.
        /// </summary>
        public CharCollection Chars
        {
            get 
            {
                if (this.m_Chars == null)
                    m_Chars = new CharCollection(Node);
                return m_Chars;
            }
        }
        /// <summary>
        /// Contains a collection of Para elements.
        /// </summary>
        public ParaCollection Paras
        {
            get 
            {
                if (this.m_Paras == null)
                    m_Paras = new ParaCollection(Node);
                return m_Paras; 
            }
        }

        /// <summary>
        /// Contains a collection of Scratch elements.
        /// </summary>
        public ScratchCollection Scratchs
        {
            get { return m_Scratchs; }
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
        /// Contains a collection of Field elements.
        /// </summary>
        public FieldCollection Fields
        {
            get { return m_Fields; }
        }

        /// <summary>
        /// Contains a collection of Control elements.
        /// </summary>
        public ControlCollection Controls
        {
            get { return m_Controls; }
        }

        /// <summary>
        /// Contains a collection of Geom elements.
        /// </summary>
        public GeomCollection Geoms
        {

            get 
            {
                if (this.m_Geoms == null)
                    m_Geoms = new GeomCollection(Node);
                return m_Geoms; 
            }
          
        }

        /// <summary>
        /// Contains a collection of Act elements.
        /// </summary>
        public ActCollection Acts
        {
            get { return m_Acts; }
        }

        /// <summary>
        /// Contains a collection of User elements.
        /// </summary>
        public UserCollection Users
        {
            get { return m_Users; }
        }

        /// <summary>
        /// Contains a collection of Prop elements.
        /// </summary>
        public PropCollection Props
        {
            get 
            {
                if (this.m_Props == null)
                    m_Props = new PropCollection(Node);
                return m_Props;
            }
            set { m_Props = value; }
        }

        /// <summary>
        /// Contains a collection of Hyperlink elements.
        /// </summary>
        public HyperlinkCollection Hyperlinks
        {
            get 
            {
                if (this.m_Hyperlinks == null)
                    m_Hyperlinks = new HyperlinkCollection(Node);
                return m_Hyperlinks; 
            }
        }

        /// <summary>
        /// Contains a collection of SmartTagDef elements.
        /// </summary>
        public SmartTagDefCollection SmartTagDefs
        {
            get { return m_SmartTagDefs; }
        }


        /// <summary>
        /// Contains a collection of Tab elements.
        /// </summary>
        public TabsCollection TabsCollection
        {
            get 
            {
                if (this.m_TabsCollection == null)
                    m_TabsCollection = new TabsCollection(Node);
                return m_TabsCollection;
            }
        }

        /// <summary>
        /// Contains an arbitrary string value that is used to supply additional information about a shape.
        /// </summary>
        public string Data1
        {
            get { return m_Data1; }
            set { m_Data1 = value; }
        }
        /// <summary>
        /// Contains an arbitrary string value that is used to supply additional information about a shape.
        /// </summary>
        public string Data2
        {
            get { return m_Data2; }
            set { m_Data2 = value; }
        }
        /// <summary>
        /// Contains an arbitrary string value that is used to supply additional information about a shape.
        /// </summary>
        public string Data3
        {
            get { return m_Data3; }
            set { m_Data3 = value; }
        }

        /// <summary>
        /// Contains Clipping Path string value.
        /// </summary>
        public string ClippingPath
        {
            get { return m_ClippingPath; }
            set { m_ClippingPath = value; }
        }
        /// <summary>
        /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
        /// </summary>
        public ForeignData ForeignData
        {
            get { return m_ForeignData; }
        }

        /// <summary>
        /// This attribute may only be present in shapes that are members of a group shape, and the group is an instance of a master. The attribute contains an ID that references the corresponding sub-shape in the master.
        /// </summary>
	    public Shape MasterShape
	    {
	        get { return m_MasterShape; }
            set { m_MasterShape = value; }
	    }
        /// <summary>
        /// The Master from which the shape inherits its data.
        /// </summary>
	    public Master Master
	    {
	        get { return m_Master; }
            set { m_Master = value; }
	    }
        /// <summary>
        /// Shape's parent.
        /// </summary>
        public Shape ParentShape
        {
            get { return m_ParentShape; }
            set { m_ParentShape = value; }
        }

        /// <summary>
        /// Shape's top level parent.
        /// </summary>
        internal Shape GetTopParentShape()
        {
            if (this.ParentShape == null)
            {
                return this;
            }
            else
            {
                return ParentShape.GetTopParentShape();
            }
            
        }



        /// <summary>
        /// Returns the top-level shape of an instance if this shape is part of a master instance. Read-only.
        /// </summary>
        public Shape RootShape
        {
            get 
            {
                return GetRShape();
            }

        }
        /// <summary>
        /// Converts a selection or an object from another application (a linked or embedded object) to a group.
        /// </summary>
        public void ConvertToGroup()
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            this.Type = TypeValue.Group;
        }

        private Shape GetRShape()
        {
            if (ParentShape != null)
            {
                return ParentShape.GetRShape();
            }
            else
            {
                return this;
            }
        }
        /// <summary>
        /// Root element of Visio objects hierarchy.
        /// </summary>
        public Diagram Diagram
        {
            get
            {
                if (m_Diagram != null)
                {
                    return m_Diagram;
                }
                else
                {
                    if (m_Page != null)
                    {
                        return m_Page.GetDiagram();
                    }
                    else
                    {
                        return m_Diagram;
                    }
                }
            }
            set { m_Diagram = value; }
        }

        /// <summary>
        /// Root element of Visio objects hierarchy.
        /// </summary>
        public Page Page
        {
            get { return m_Page; }
            set { m_Page = value; }
        }


        /// <summary>
        /// text formats for ar.
        /// </summary>
        internal ArrayList TextInfos
        {
            get { return m_textInfos; }
            set { m_textInfos = value; }
        }
        private ArrayList m_textInfos;
        /// <summary>
        /// Get Connectors type
        /// </summary>
        public ConnectorsTypeValue GetConnectorsType()
        {
            if(
                this.m_Layout.ShapeRouteStyle.Value != ShapeRouteStyleValue.RightAngle
                && this.m_Layout.ConLineRouteExt.Value == ConLineRouteExtValue.Straight)
            {
                return ConnectorsTypeValue.StraightLines;
            }
            else if(this.m_Layout.ShapeRouteStyle.Value == ShapeRouteStyleValue.RightAngle
                && this.m_Layout.ConLineRouteExt.Value == ConLineRouteExtValue.Straight)
            {
                return ConnectorsTypeValue.RightAngle;
            }
            else if (this.m_Layout.ShapeRouteStyle.Value == ShapeRouteStyleValue.RightAngle
                && this.m_Layout.ConLineRouteExt.Value == ConLineRouteExtValue.Curved)
            {
                return ConnectorsTypeValue.CurvedLines;
            }
            else
            {
                return ConnectorsTypeValue.Undefined;
            }

        }

       

        /// <summary>
        /// Set Connectors type
        /// </summary>
        /// <param name="type">Connectors type value</param>
        public void SetConnectorsType(ConnectorsTypeValue type)
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            switch (type)
          {
              case ConnectorsTypeValue.StraightLines:
                  ConnectorsHelper.CreateStraightConnector(this);
                  //DiagramNet-51292 set middle text if line is straight
                  this.TextXForm.TxtPinX.Value = this.XForm.Width.Value/2;
                  this.TextXForm.TxtPinY.Value = this.XForm.Height.Value / 2;
                  this.m_Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.CenterToCenter;
                  this.m_Layout.ConLineRouteExt.Value = ConLineRouteExtValue.Straight;
                  break;
              case ConnectorsTypeValue.RightAngle:
                  ConnectorsHelper.CreateRightAngleConnector(this);
                  this.m_Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.RightAngle;
                  this.m_Layout.ConLineRouteExt.Value = ConLineRouteExtValue.Straight;
                  break;
              case ConnectorsTypeValue.CurvedLines:
                  ConnectorsHelper.CreateCurvedLinesConnector(this);
                  this.m_Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.RightAngle;
                  this.m_Layout.ConLineRouteExt.Value = ConLineRouteExtValue.Curved;
                  break;
              default:
              break;
          }

        }

        /// <summary>
        /// Returns RelationFlag that represents the relationship of one shape to another shape.
        /// </summary>
        /// <param name="shape">Shape</param>
        public RelationFlag GetRelationFlag(Shape shape)
        {
            return new ShapeManipulationHelper(this).GetRelationFlag(this,shape);
        }

        /// <summary>
        /// Returns RelationShapeCollection that represents the relationshapes of one shape.
        /// </summary>
        public RelationShapeCollection GetRelationShapeCollection()
        {
            return new ShapeManipulationHelper(this).GetRelationMap(this);
        }

        /// <summary>
        /// Determines whether the shape behaves as a one-dimensional (1-D) object. Read-only.
        /// </summary>
        public bool OneD
        {
            get
            {
                return this.XForm1D!=null&& !(this.XForm1D.BeginX.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.BeginY.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.EndX.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.EndY.Value == ShareConst.DoubleDefault);
            }
        }

        /// <summary>
        /// Determines whether the shape behaves as a two-dimensional (2-D) object. 
        /// </summary>
        public bool TwoD
        {
            get
            {
                return (this.XForm1D == null || (this.XForm1D.BeginX.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.BeginY.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.EndX.Value == ShareConst.DoubleDefault &&
                    this.XForm1D.EndY.Value == ShareConst.DoubleDefault));
            }
            set
            {
                if (Page != null)
                {
                    this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
                }
                if (value)
                {
                    XForm1D = new XForm1D(this.Node);
                }
                else
                {
                    this.XForm1D = new XForm1D(this.Node);
                    this.XForm1D.BeginX.Value = 0;
                }
            }

        }


        /// <summary>
        /// Returns the index of a shape in the z-order except the guide shape. 
        /// </summary>
        public int ZOrderIndex
        {
            get
            {
                return this.Index;
            }
        }
        internal int Index
        {
            get
            {
                int index = -1;
                if (this.Page == null || this.Page.Shapes == null)
                {
                    return 0;
                }
                for (int i = 0; i < this.Page.Shapes.Count; i++)
                {
                    Shape s = this.Page.Shapes[i];
                    if (s.Type == TypeValue.Guide)
                    {
                        continue;
                    }
                    else
                    {
                        index++;
                        if (s == this)
                        {
                            return index;
                        }
                    }
                }
                return -1;
            }
        }
       

        internal void CalculateFiedsValue()
        {
            foreach (Field fld in Fields)
            {
                fld.Value.Val = this.GetFormulaString(fld.Value.Val, fld);
            }
        }


        /// <summary>
        /// current page
        /// </summary>
        internal Page CurrentPage
        {
            get { return m_CurrentPage; }
            set { m_CurrentPage = value; }
        }


        internal bool IsConnector()
        {
            const string Connector = "Connector";
            return (this.FillStyle != null && this.FillStyle.NameU == Connector)
                || (this.LineStyle != null && this.LineStyle.NameU == Connector)
                || (this.TextStyle != null && this.TextStyle.NameU == Connector)
                || (this.MasterShape != null && this.MasterShape.FillStyle != null && this.MasterShape.FillStyle.NameU == Connector)
                || (this.MasterShape != null && this.MasterShape.LineStyle != null && this.MasterShape.LineStyle.NameU == Connector)
                || (this.MasterShape != null && this.MasterShape.TextStyle != null && this.MasterShape.TextStyle.NameU == Connector);
        }
        
        internal string GetFormulaString(string text, Field fld)
        {
            string result = text;
            int number = 0;
            bool needParse = true;;
            Page p = this.CurrentPage;
            int count = 0;
            foreach(Page page in this.Diagram.Pages)
            {
                if(page.Background != BOOL.True)
                {
                    count++;
                }
            }
            int cIndex = fld.Value.Ufev.F.IndexOf("PAGECOUNT(");
            if (cIndex != -1)
            {
                needParse = false;
            }

            string formula = fld.Value.Ufev.F.Replace("PAGECOUNT()", count.ToString()).Replace("\"", "").Replace("&", "");

            int textIndex = formula.IndexOf("SHAPETEXT(");
            if (textIndex != -1)
            {
                
                int indCloseBracet = FormulasParser.GetIndexOfClosingBracet(formula, textIndex+9);
                string t = formula.Substring(textIndex+10,indCloseBracet-10);
                int indPage = t.IndexOf("Pages");
                int indSheet = t.IndexOf("Sheet.");
                int indMark = t.IndexOf("!");

                Match pageMatch = Regex.Match(t, @"Pages\[([^\]]+)\]");
                if (pageMatch.Success)
                {
                    string pageName = pageMatch.Groups[1].Value;
                    p = this.Diagram.Pages.GetPage(pageName);
                }

                Match sheetMatch = Regex.Match(t, @"Sheet\.(\d+)");
                if (sheetMatch.Success)
                {
                    string id = sheetMatch.Groups[1].Value;
                   
                    Shape shape = p.Shapes.GetShapeIncludingChild(PalFormatter.ParseInt(id));
                    if(shape == null)
                    {
                        shape = this.Page.Shapes.GetShapeIncludingChild(PalFormatter.ParseInt(id));
                    }
                    if (shape != null)
                    {
                        string shapetext = shape.GetPureText().Trim('\n');

                        formula = formula.Substring(0,textIndex)+ shapetext + formula.Substring(indCloseBracet+1, formula.Length-1 - indCloseBracet);
                    }
                  
                }

            }
            if (formula.IndexOf("PAGENUMBER()")!=-1)
            {
                if (p != null && p.Background != BOOL.True)
                    number = p.Index + 1;
                else
                    number = 0;
                string newFormula = formula.Replace("PAGENUMBER()", number.ToString());
                if (needParse)
                {
                    VariablesKeeper variables = new VariablesKeeper(this);
                    FormulasParser parser = new FormulasParser(variables);
                    double r = parser.Parse(newFormula);
                    if (!double.IsNaN(r))
                    {
                        int output = (int)r;
                        result = output.ToString();
                    }
                }
                else
                {
                    result = newFormula;
                }
            }
            else if (formula.IndexOf("PAGENAME()") != -1)
            {
                string pageName = "";
                if (p == null)
                {
                    Page page = this.Page;
                    if (page != null)
                    {
                        pageName = page.Name != null&& page.Name.Length > 0 ? page.Name : page.NameU;
                    }
                }
                else if(p != null)
                {
                    pageName =  p.Name != null && p.Name.Length>0  ? p.Name : p.NameU;
                }
               
                string newFormula = formula.Replace("PAGENAME()", pageName);

                result = newFormula;
            }
            else if (formula == "TITLE()")
            {
                result = this.Diagram.DocumentProps.Title;
            }
            else if (formula == "DATA1()")
            {
                result = this.Data1;
            }
            else if (formula == "DATA2()")
            {
                result = this.Data2;
            }
            else if (formula == "DATA3()")
            {
                result = this.Data3;
            }
            else if (formula == "CREATOR()")
            {
                result = this.Diagram.DocumentProps.Creator;
            }
            else if (formula == "Inh")
            {
            }
            else if (formula == "DOCLASTEDIT()")
            {
            }
            else if (formula.IndexOf("!") != -1 && formula.IndexOf("(") ==-1)
            {
                result = Parse(text, formula);
            }


            if (fld.Value.Ufev.F == "Inh" && this.MasterShape != null&& this.MasterShape.Fields!=null) 
            {
                VariablesKeeper variables = new VariablesKeeper(this);
                FormulasParser parser = new FormulasParser(variables);
                Field mField = this.MasterShape.Fields.GetFieldByIx(fld.IX);
                if (mField != null)
                {
                    if (mField.Value.Ufev.F.IndexOf("User.ValueText") != -1)
                    {
                        string str = parser.ParseString(this, mField.Value.Ufev);
                        if (str == "")
                        {
                            return result;
                        }
                        else
                        {
                            result = str;
                        }
                    }
                    else
                    {
                        result = this.GetFormulaString(result, mField);
                    }
                }

            }

            return result;
        }
        private string Parse(string text, string formula)
        {
            string result = text;
            int index = formula.IndexOf("!") + 1;
            string sheet = formula.Substring(0, index - 1);
            string behind = formula.Substring(index);
            if (behind.IndexOf(".") != -1)
            {

                string user = behind.Substring(0, behind.IndexOf("."));
                string name = behind.Substring(behind.IndexOf(".") + 1);
                if (name.IndexOf(".") != -1)
                {
                    name = name.Substring(0, name.IndexOf("."));
                }
                if (Users != null)
                {
                    foreach (User u in this.Users)
                    {
                        if (u.Name == name)
                        {
                            result = u.Value.Val;
                        }
                    }
                }
                int sIndex = sheet.IndexOf(".") + 1;
                if (sIndex != -1)
                {
                    string id = sheet.Substring(sIndex);
                    if (MiscUtils.IsNumber(id))
                    {
                        int shapeId = PalFormatter.ParseInt(id);
                        if (Page != null)
                        {
                            Shape shape = Page.Shapes.GetShape(shapeId);
                            if (shape != null)
                            {
                                if (user == "Prop"&& shape.Props != null)
                                {
                                    Prop prop = shape.Props.GetPropByName(name);
                                    if (prop != null)
                                    {
                                        return prop.Value.Val;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (sheet.IndexOf(".") != -1)
            {
                int sheetIndex = sheet.IndexOf(".") + 1;
                if (sheetIndex != -1)
                {
                    string id = sheet.Substring(sheetIndex);
                    if (MiscUtils.IsNumber(id))
                    {
                        int shapeId = PalFormatter.ParseInt(id);
                        if (Page != null)
                        {
                            Shape shape = Page.Shapes.GetShape(shapeId);
                            if (shape != null)
                            {
                                if (behind == "DATA1()")
                                {
                                    return shape.Data1;
                                }
                                else if (behind == "DATA2()")
                                {
                                    return shape.Data2;
                                }
                                else if (behind == "DATA3()")
                                {
                                    return shape.Data3;
                                }
                                else if (behind.IndexOf("TheText") != -1 && sheet.IndexOf("SHAPETEXT") != -1)
                                {
                                    if (shape.Text!=null && shape.Text.Value.Text.IndexOf(text) == -1)
                                    {
                                        return shape.Text.Value.Text;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            
            return result;

        }

        

        internal ThemeProps ThemeProps
        {
            get { return m_ThemeProps; }
        }
        /// <summary>
        /// Apply a preset theme to this shape
        /// </summary>
        public PresetThemeValue PresetTheme
        {
            set
            {
                this.Diagram.Themes.ConfirmThemeImported((int)value);
                Theme.SetPresetTheme(this.ThemeProps, value);
            }
        }
        /// <summary>
        /// Apply a preset theme variant to this shape
        /// </summary>
        public PresetThemeVariantValue PresetThemeVariant
        {
            set
            {
                Theme.SetPresetThemeVariant(this.ThemeProps, value);
            }
        }
        /// <summary>
        /// Apply a preset theme variant quickstyle to this shape
        /// </summary>
        public PresetQuickStyleValue PresetThemeQuickStyle
        {
            set
            {
                Theme.SetPresetThemeQuickStyle(this.ThemeProps, value);
            }
        }
        /// <summary>
        /// pply a preset theme variant quickstyle to this shape, like theme styles options in shape styles dropdown list 
        /// </summary>
        /// <param name="styleIndex">the row of style matrics</param>
        /// <param name="colorIndex">the column of style matrics</param>
        public void SetPresetThemeStyleMatrics(PresetStyleMatricsValue styleIndex, PresetColorMatricsValue colorIndex)
        {
            Theme.SetPresetThemeStyleMatrics(this, styleIndex, colorIndex);
        }
        internal bool HasText
        {
            get
            { 
                if(!m_hasText && this.Text!=null)
                {
                    return this.Text.Value.Text.Length > 0;
                }
                return m_hasText; 
            }
            set { m_hasText = value; }
        }

        internal bool HasSpecialGeom 
        {
            get
            {
                GeomCollection geoms = this.Geoms;
                if (geoms!=null && geoms.Count == 1)
                {
                    Geom geom = geoms[0];
                    if (geom.CoordinateCol.Count == 3 && this.ParentShape != null && geom.NoFill.Value == BOOL.True && geom.NoSnap.Value == BOOL.True)
                    {
                        return true;
                    }
                }
                return false;
            }
        }
        
        #endregion

        #region Public methods

        ///// <summary>
        ///// Copy shape from source.
        ///// </summary>
        /// <param name="source">Source shape</param>
        public void Copy(Shape source)
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            this.m_Id = source.Page==null?source.ID : source.Page.Shapes.GetMaxId()+source.ID;
           this.m_Type = source.m_Type;
           this.Name = source.Name;
           this.NameU = source.NameU;
           this.XForm = new XForm(Node);
           this.XForm = (XForm)source.XForm.Clone();
          if (source.XForm1D != null && !source.XForm1D.IsDefault)
          {
              this.XForm1D = new XForm1D(Node);
              this.XForm1D = (XForm1D)source.XForm1D.Clone();
          }
          if (source.m_TextXForm != null && !source.m_TextXForm.IsDefault)
          {
              this.m_TextXForm = new TextXForm(Node);
              this.m_TextXForm = (TextXForm)source.m_TextXForm.Clone();
          }
          if (source.TextBlock != null && !source.TextBlock.IsDefault)
          {
              this.m_TextBlock = new TextBlock(Node);
              SetInternalTextBlock((TextBlock)source.TextBlock.Clone());
          }
          if (source.m_Align != null && !source.m_Align.IsDefault)
          {
              this.m_Align = new Align(Node);
              this.m_Align = (Align)source.m_Align.Clone();
          }

          if (source.Chars != null && source.Chars.Count >0)
          {
              this.m_Chars = new CharCollection(Node);
              foreach (Char ch in source.Chars)
              {
                  Char newChar = new Char();
                  newChar = (Char)ch.Clone();
                  m_Chars.Add(newChar);
              }
          }

          if (source.Connections != null && source.Connections.Count > 0)
          {
              this.m_Connections = new ConnectionCollection(Node);
              foreach (Connection co in source.Connections)
              {
                  Connection newCo = new Connection();
                  newCo = (Connection)co.Clone();
                  m_Connections.Add(newCo);
              }
          }
          if (source.ConnectionABCDs != null && source.ConnectionABCDs.Count > 0)
          {
              this.m_ConnectionABCDs = new ConnectionABCDCollection(Node);
              foreach (ConnectionABCD co in source.ConnectionABCDs)
              {
                  ConnectionABCD newCo = new ConnectionABCD();
                  newCo = (ConnectionABCD)co.Clone();
                  m_ConnectionABCDs.Add(newCo);
              }
          }
          if (source.Controls != null && source.Controls.Count > 0)
          {
              this.m_Controls = new ControlCollection(Node);
              foreach (Control co in source.Controls)
              {
                  Control newCo = new Control();
                  newCo = (Control)co.Clone();
                  m_Controls.Add(newCo);
              }
          }
           this.m_Data1 = source.m_Data1;
           this.m_Data2 = source.m_Data2;
           this.m_Data3 = source.m_Data3;
           this.m_Del = source.m_Del;

           if (source.m_Event != null && !source.m_Event.IsDefault)
           {
               this.m_Event = new Event(Node);
               this.m_Event = (Event)source.m_Event.Clone();
           }

           if (source.Fields != null && source.Fields.Count > 0)
           {
               this.m_Fields = new FieldCollection(Node);
               foreach (Field fld in source.Fields)
               {
                   Field newFld = new Field();
                   newFld = (Field)fld.Clone();
                   m_Fields.Add(newFld);
               }
           }

           if (source.Geoms != null && source.Geoms.Count > 0)
           {
               this.m_Geoms = new GeomCollection(Node);
               foreach (Geom geom in source.Geoms)
               {
                   Geom newGeom = new Geom();
                   newGeom = (Geom)geom.Clone();
                   m_Geoms.Add(newGeom);
               }
           }

           if (source.Hyperlinks != null && source.Hyperlinks.Count > 0)
           {
               this.m_Hyperlinks = new HyperlinkCollection(Node);
               foreach (Hyperlink link in source.Hyperlinks)
               {
                   Hyperlink newLink = new Hyperlink();
                   newLink = (Hyperlink)link.Clone();
                   m_Hyperlinks.Add(newLink);
               }

           }

           if (source.Shapes != null && source.Shapes.Count > 0)
           {
               this.m_Shapes = new ShapeCollection(Node);
               foreach (Shape shape in source.Shapes)
               {
                   Shape newShape = new Shape(Node);
                   newShape.Copy(shape);
                   m_Shapes.Add(newShape);
               }
           }

           if (source.Text != null && !source.Text.IsDefault)
           {
               this.m_Text = new Text();
               this.m_Text = (Text)source.Text.Clone();
           }

           if (source.TabsCollection != null && source.TabsCollection.Count > 0)
           {
               this.m_TabsCollection = new TabsCollection(Node);
               foreach (TabCollection tabs in source.TabsCollection)
               {
                   TabCollection newTabs = new TabCollection(Node);
                   foreach (Tab tab in tabs)
                   {
                       Tab newTab = new Tab(Node);
                       newTab = (Tab)tab.Clone();
                       newTabs.Add(newTab);
                   }
                   m_TabsCollection.Add(newTabs);
               }

           }

           if (source.LineStyle != null)
           {
               this.m_LineStyle = new StyleSheet();
               this.m_LineStyle = (StyleSheet)source.m_LineStyle.Clone();
           }
           if (source.FillStyle != null)
           {
               this.m_FillStyle = new StyleSheet();
               this.m_FillStyle = (StyleSheet)source.FillStyle.Clone();
           }
           if (source.TextStyle != null)
           {
               this.m_TextStyle = new StyleSheet();
               this.m_TextStyle = (StyleSheet)source.TextStyle.Clone();
           }

           if (source.m_Line != null && !source.m_Line.IsDefault)
           {
               this.m_Line = new Line(Node);
               this.m_Line = (Line)source.m_Line.Clone();

           }
       
           if (source.m_Fill != null && !source.m_Fill.IsDefault)
            {
                this.m_Fill = new Fill(Node);
                this.m_Fill = (Fill)source.m_Fill.Clone();
            }
            if (source.m_Master != null)
            {
                this.Master = new Master();
                this.Master.ID = source.m_Master.ID;
                Master = (Master)source.m_Master.Clone();
            }

            if (source.m_MasterShape != null)
            {
                m_MasterShape = new Shape(Node);
                m_MasterShape.Copy(source.m_MasterShape);
            }
            if (source.m_Paras != null && source.m_Paras.Count > 0)
            {
                this.m_Paras = new ParaCollection(Node);
                foreach (Para para in source.m_Paras)
                {
                    Para newPara = new Para();
                    newPara = (Para)para.Clone();
                    m_Paras.Add(newPara);
                }

            }
            if (source.m_Props != null && source.m_Props.Count > 0)
            {
                this.m_Props = new PropCollection(Node);
                foreach (Prop prop in source.m_Props)
                {
                    Prop newProp = new Prop();
                    newProp = (Prop)prop.Clone();
                    m_Props.Add(newProp);
                }

            }

            if (source.m_Layout != null)
            {
                this.m_Layout = new Layout(Node);

                m_Layout = (Layout)source.Layout.Clone();               

            }

            if (source.m_Users != null && source.m_Users.Count > 0)
            {
                this.m_Users = new UserCollection(Node);
                foreach (User user in source.m_Users)
                {
                    User newUser = new User();
                    newUser = (User)user.Clone();
                    m_Users.Add(newUser);
                }
            }
            if (source.m_Foreign != null && !source.m_Foreign.IsDefault)
            {
                this.m_Foreign = new Foreign(Node);
                m_Foreign = (Foreign)source.m_Foreign.Clone();
            }
            if (source.m_ForeignData != null && source.m_ForeignData.Value != null)
            {
                this.m_ForeignData = new ForeignData(Node);
                m_ForeignData = (ForeignData)source.m_ForeignData.Clone();
            }
            if (source.m_ForeignData != null && source.m_ForeignData.ImageData != null)
            {
                byte[] imageData = source.m_ForeignData.ImageData;
                this.m_ForeignData.ImageData = new byte[imageData.Length];
                Array.Copy(imageData, this.m_ForeignData.ImageData, imageData.Length);
            }

            if (source.m_ForeignData != null && source.m_ForeignData.ObjectData != null)
            {
                byte[] objectData = source.m_ForeignData.ObjectData;
                this.m_ForeignData.ObjectData = new byte[objectData.Length];
                this.m_ForeignData.ObjectType = source.m_ForeignData.ObjectType;
                Array.Copy(objectData, this.m_ForeignData.ObjectData, objectData.Length);
                m_ForeignData.SetInternalVsdxValue(objectData);
            }

            if (source.m_ThemeProps != null && !source.m_ThemeProps.IsDefault)
            {
                this.m_ThemeProps = new ThemeProps(Node);
                m_ThemeProps = (ThemeProps)source.m_ThemeProps.Clone();
            } 
        }
  

        /// <summary>
        /// Brings the shape to the front of the z-order.
        /// </summary>
        public void BringToFront()
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            ShapeCollection shapes = new ShapeManipulationHelper(this).GetParentCollection();
            int index = shapes.IndexOf(this);
            if (index < 0 || index == shapes.Count - 1)
                return;
            shapes.RemoveAt(index);
            shapes.Insert(shapes.Count, this);
        }

        /// <summary>
        /// Moves the shape to the back of the z-order.
        /// </summary>
        public void SendToBack()
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            ShapeCollection shapes = new ShapeManipulationHelper(this).GetParentCollection();
            int index = shapes.IndexOf(this);
            if (index <= 0)
                return;
            shapes.RemoveAt(index);
            shapes.Insert(0, this);
        }

        

        /// <summary>
        /// Returns an array that contains the identifiers (IDs) of the shapes that are connected to the shape.
        /// </summary>
        /// <param name="flag">Filters the array of returned shape IDs by the directionality of the connectors. See Remarks for possible values<see cref="Aspose.Diagram.ConnectedShapesFlags"/>.</param>
        /// <param name="categoryFilter">Filters the array of returned shape IDs by limiting it to the IDs of shapes that match the specified category<see cref="System.String"/>.</param>
        /// <returns>IDs array<see cref="System.Int64"/>.</returns>
        public long[] ConnectedShapes(ConnectedShapesFlags flag,
            string categoryFilter)
        {
            return new ShapeManipulationHelper(this).ConnectedShapes(flag,
                categoryFilter);
        }
        /// <summary>
        ///Indicates whether this shape is in a group shape.
        /// </summary>
        public bool IsInGroup()
        {
            if (ParentShape != null)
            {
                return true;
            }
            return false;
        }


        /// <summary>
        ///Indicates whether this two shapes are connected.
        /// </summary>
        /// <param name="shape">shape</param>
        public bool IsConnected(Shape shape)
        {
            long[] shapes = new ShapeManipulationHelper(this).ConnectedShapes(ConnectedShapesFlags.ConnectedShapesAllNodes,null);
            for (int i = 0; i < shapes.Length; i++)
            {
                long id = shapes[i];
                if (id == shape.ID)
                {
                    return true;
                }
            }
            return false;
        }

        
        /// <summary>
        ///Center the shape with respect to the extent of the page
        /// </summary>
        public void CenterDrawing()
        {
            this.XForm.PinX.Value = this.Page.PageSheet.PageProps.PageWidth.Value / 2;
            this.XForm.PinY.Value = this.Page.PageSheet.PageProps.PageHeight.Value / 2;
        }

        /// <summary>
        ///Indicates whether this two shapes are glued.
        /// </summary>
        /// <param name="shape">shape</param>
        public bool IsGlued(Shape shape)
        {
            long[] shapes = new ShapeManipulationHelper(this).GluedShapes(GluedShapesFlags.GluedShapesAll1D, null,null);
            for (int i = 0; i < shapes.Length; i++)
            {
                long id = shapes[i];
                if (id == shape.ID)
                {
                    return true;
                }
            }
            return false;
        }

       
        
        /// <summary>
        /// Returns an array that contains the identifiers of the shapes that are glued to a shape.
        /// </summary>
        /// <param name="flag">The dimensionality and directionality of the connection points of the shapes to return.See Remarks for possible values<see cref="Aspose.Diagram.GluedShapesFlags"/>.</param>
        /// <param name="categoryFilter">Filters the array of returned shape IDs by limiting it to the IDs of shapes that match the specified category<see cref="System.String"/>.</param>
        /// <param name="otherShape">Optional: additional shape to which returned shapes must also be glued, can be <see cref="Aspose.Diagram.Shape"/> or null.</param>
        /// <returns>IDs array<see cref="System.Int64"/>.</returns>
        public long[] GluedShapes(GluedShapesFlags flag,
            string categoryFilter,Shape otherShape)
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            return new ShapeManipulationHelper(this).GluedShapes(flag,
                categoryFilter, otherShape);
        }

        /// <summary>
        /// Returns an array that contains the identifiers of the shapes that are depends on a shape.
        /// </summary>
        /// <returns>IDs array<see cref="System.Int64"/>.</returns>
        public long[] DependsOnShapes()
        {
            return new ShapeManipulationHelper(this).DependsOnShapes(this);
        }

        
        /// <summary>
        /// Sets new angle of shape.
        /// The angle's unit is radian.
        /// </summary>
        /// <param name="angle">New angle which unit is radian not degree<see cref="System.Double"/>.</param>
        public void SetAngle(double angle)
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            this.XForm.Angle.Value = angle;
            this.XForm.Angle.Ufe.F = "";
            RecalculateGeomCoordinates();
        }

        private void RecalculateGeomCoordinates()
        {
            VariablesKeeper variables = new VariablesKeeper(this);
            GeomsHelper.SetShapePositionF(this, variables);
            if (this.Master == null)
            {
                FormulasHelper.SetEmptyFormulas(this.XForm);
             }
          new ShapeManipulationHelper(this).RecalculateGeomCoordinates(this, variables);
        }
        

        /// <summary>
        /// Get the text string of a shape .
        /// </summary>
        internal String GetInternalText()
        {
            StringBuilder result = new StringBuilder();
            if (Text!=null && this.Text.Value.Count > 0)
            {
                for (int i = 0; i < this.Text.Value.Count; i++)
                {
                    FormatTxt formatTxt = Text.Value[i];

                    if (formatTxt is Txt)
                    {
                        result.Append(formatTxt.Value);
                    }
                    else if (formatTxt is Fld)
                    {
                        string str = formatTxt.Value;
                        int index = str.IndexOf(">");
                        if (index != -1)
                        {
                            string c = str.Substring(index + 1);
                            int closeIndex = c.IndexOf("<");
                            if (closeIndex != -1)
                            {
                                string text = c.Substring(0, closeIndex);
                                result.Append(text);
                            }
                        }

                    }
                }
            }
            else
            {
                if(this.MasterShape != null&& this.MasterShape.Text!=null && this.MasterShape.Text.Value.Count > 0)
                {
                    for (int i = 0; i < this.MasterShape.Text.Value.Count; i++)
                    {
                        FormatTxt formatTxt = this.MasterShape.Text.Value[i];

                        if (formatTxt is Txt)
                        {
                            result.Append(formatTxt.Value);
                        }
                        else if (formatTxt is Fld)
                        {
                            Fld fld = (Fld)formatTxt;
                            if (Fields != null)
                            {
                                Field field = this.Fields.GetField(fld.IX);
                                if (field != null)
                                {
                                    string str = field.Value.Val;
                                    int index = str.IndexOf(">");
                                    if (index != -1)
                                    {
                                        string c = str.Substring(index + 1);
                                        int closeIndex = c.IndexOf("<");
                                        if (closeIndex != -1)
                                        {
                                            string text = c.Substring(0, closeIndex);
                                            result.Append(text);
                                        }
                                    }
                                    else
                                    {
                                        result.Append(str);
                                    }
                                }
                            }

                        }
                    }
                }
            }
            return UriUtil.ReplaceEscapeChars(result.ToString());
        }

              /// <summary>
        /// Get the text displayed on the interface
        /// </summary>
        public String GetDisplayText()
        {
            if (this.Type == TypeValue.Group)
            {
                if (this.Group.IsTextEditTarget.Value == BOOL.False
                    || (this.MasterShape != null && MasterShape.Group.IsTextEditTarget.Value == BOOL.False))
                {
                    Shape last = ShapeManipulationHelper.GetLastShape(this);
                    if (last != null)
                    {
                        return last.GetInternalText();
                    }
                }
            }
            return GetInternalText();
        }

        /// <summary>
        /// Get the text string
        /// </summary>
        public String GetPureText()
        {
            return GetInternalText();
        }
  
        /// <summary>
        /// Replace the text string of a shape .
        /// </summary>
        public void ReplaceText(string text,string replaceText)
        {
            if (Page != null)
            {
                this.Page.MarkChanged(Page.CHANGE_FLAG_SHAPE);
            }
            for (int i = 0; i < this.Text.Value.Count; i++)
            {
                FormatTxt formatTxt = Text.Value[i];
                if (formatTxt is Txt)
                {
                    if (formatTxt.Value.Trim('\n').Trim('\r') == text)
                    {
                        Txt txt = (Txt)formatTxt;
                        txt.Text = replaceText;
                    }
                }
            }
        }



        #endregion Public methods

        #region Private methods
        internal void Init()
        {
            m_Shapes = new ShapeCollection(Node);
            m_KeepGroupShapes = new ShapeCollection(Node);
            m_Text = new Text(Node);
            m_XForm = new XForm(Node);

            m_Line = new Line(Node);
            m_Fill = new Fill(Node);

            m_XForm1D = new XForm1D(Node);
            m_Event = new Event(Node);
            m_LayerMem = new LayerMem(Node);
            m_Foreign = new Foreign(Node);
            m_TextBlock = new TextBlock(Node);
            m_TextXForm = new TextXForm(Node);
            m_Align = new Align(Node);
            m_Protection = new Protection(Node);
            m_Help = new Help(Node);
            m_Misc = new Misc(Node);
            m_Image = new Image(Node);
            m_Group = new Group(Node);
            m_Layout = new Layout(Node);
            m_Chars = new CharCollection(Node);
            m_Paras = new ParaCollection(Node);
            m_TabsCollection = new TabsCollection(Node);
            m_Scratchs = new ScratchCollection(Node);
            m_Connections = new ConnectionCollection(Node);
            m_ConnectionABCDs = new ConnectionABCDCollection(Node);
            m_Fields = new FieldCollection(Node);
            m_Controls = new ControlCollection(Node);
            m_Geoms = new GeomCollection(Node);
            m_Acts = new ActCollection(Node);
            m_Users = new UserCollection(Node);
            m_Props = new PropCollection(Node);
            m_Hyperlinks = new HyperlinkCollection(Node);
            m_SmartTagDefs = new SmartTagDefCollection(Node);
            m_ForeignData = new ForeignData(Node);
            m_ThemeProps = new ThemeProps(Node);

        }

        
        #endregion

        #region Internal Class

        internal class ShapeNode : Node
        {
            #region Private fields
            private Shape m_obj;
            #endregion

            #region Public Constructors
            internal ShapeNode(Shape obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ShapeNode(Shape obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return Obj.IsDefault; }
            }

            internal Shape Obj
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
