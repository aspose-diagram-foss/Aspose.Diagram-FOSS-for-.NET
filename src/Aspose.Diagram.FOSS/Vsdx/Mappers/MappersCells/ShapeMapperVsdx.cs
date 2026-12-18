using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for ShapeMapperXML class (Vsdx).
	/// </summary>
    internal class ShapeMapperVsdx : VsdxMapperDiagram
	{

		#region Private fields
	    private Diagram m_diagram;
        private Shape m_Shape;
        private Shape m_ParentShape;
        private int m_index;
		#endregion

		#region Public Constructors 
        public ShapeMapperVsdx(Shape parentShape,int index,Diagram diagram, Shape shape, VsdxXmlHelper xmlHelper)
            : base(shape.Node, xmlHelper)
        {
            m_ParentShape = parentShape;
            m_diagram = diagram;
            m_Shape = shape;
            m_index = index;
            InitGroup();
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            XFormMapperVsdx xformV = new XFormMapperVsdx(m_Shape.XForm, XmlHelperR);
            XForm1DMapperVsdx xform1DV = new XForm1DMapperVsdx(m_Shape.XForm1D, XmlHelperR);
            ProtectionMapperVsdx protectionv = new ProtectionMapperVsdx(m_Shape.Protection, XmlHelperR);
            LineMapperVsdx linev = new LineMapperVsdx(m_Shape.Line, XmlHelperR);
            FillMapperVsdx fillv = new FillMapperVsdx(m_Shape.Fill, XmlHelperR);
            GradientLineMapperVsdx gradientLinev = new GradientLineMapperVsdx(m_Shape.Line, XmlHelperR);
            GradientFillMapperVsdx gradientFillv = new GradientFillMapperVsdx(m_Shape.Fill, XmlHelperR);
            GroupMapperVsdx groupv = new GroupMapperVsdx(m_Shape.Group, XmlHelperR);
            EventMapperVsdx eventv = new EventMapperVsdx(m_Shape.Event, XmlHelperR);
            HelpMapperVsdx helpv = new HelpMapperVsdx(m_Shape.Help, XmlHelperR);
            LayoutMapperVsdx layoutv = new LayoutMapperVsdx(m_Shape.Layout, XmlHelperR);
            TextXFormMapperVsdx textxformv = new TextXFormMapperVsdx(m_Shape.TextXForm, XmlHelperR);
            TextBlockMapperVsdx textblockv = new TextBlockMapperVsdx(m_Shape.TextBlock, XmlHelperR);
            ThemePropsMapperVsdx themev = new ThemePropsMapperVsdx(m_Shape.ThemeProps, XmlHelperR);
            MiscMapperVsdx miscv = new MiscMapperVsdx(m_Shape.Misc, XmlHelperR);
            ForeignMapperVsdx foreignv =  new ForeignMapperVsdx(m_Shape.Foreign, XmlHelperR);
            ImageMapperVsdx imagev = new ImageMapperVsdx(m_Shape.Image, XmlHelperR);

            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadCellElement(element, Node.NodeName))//some element exist 
            {
                xformV.LoadChildElements(element.Value);
                xform1DV.LoadChildElements(element.Value);
                protectionv.LoadChildElements(element.Value);
                themev.LoadChildElements(element.Value);
                linev.LoadChildElements(element.Value);
                fillv.LoadChildElements(element.Value);
                gradientLinev.LoadChildElements(element.Value);
                gradientFillv.LoadChildElements(element.Value);
                groupv.LoadChildElements(element.Value);
                eventv.LoadChildElements(element.Value);
                helpv.LoadChildElements(element.Value);
                layoutv.LoadChildElements(element.Value);
                textxformv.LoadChildElements(element.Value);
                textblockv.LoadChildElements(element.Value);
                miscv.LoadChildElements(element.Value);
                foreignv.LoadChildElements(element.Value);
                imagev.LoadChildElements(element.Value);

                switch (element.Value)
                {
                    case DGConst.ActionTag:
                        LoadSmartTagDef();
                        break;
                    case DGConst.TabsConst.Tabs:
                        LoadTabs();
                        break;
                    case DGConst.ScratchConst.Scratch:
                        LoadScratch();
                        break;
                    case DGConst.ConnectionConst.Connection:
                        LoadConnection();
                        break;
                    case DGConst.ControlConst.Control:
                        LoadControls();
                        break;
                    case DGConst.UserConst.User:
                        LoadUsers();
                        break;
                    case DGConst.ActConst.ActionVsdx:
                        LoadActions();
                        break;
                    case DGConst.PropConst.Property:
                        LoadProps();
                        break;
                    case "lc:Property":
                        LoadLcProps();
                        break;
                    case DGConst.CharConst.CharVsdx:
                        LoadChars();
                        break;
                    case DGConst.GeomConst.GeomVsdx:
                        LoadGeom();
                        break;
                    case DGConst.HyperlinkConst.Hyperlink:
                        LoadHyperlinks();
                        break;
                    case ShapeConst.Shapes:
                        LoadShapes();
                        break;
                    case DGConst.TextConst.Text:
                        LoadText();
                        break;
                    case DGConst.ParaConst.ParaVsdx:
                        LoadParas();
                        break;
                    case DGConst.FieldConst.Field:
                        LoadFields();
                        break;
                    case DGConst.ForeignDataConst.ForeignData:
                        LoadForeignData();
                        break;
                    case DGConst.LayerMemConst.LayerMember:
                        LoadLayerMem();
                        break;
                    case DGConst.Data1:
                        LoadData1();
                        break;
                    case DGConst.Data2:
                        LoadData2();
                        break;
                    case DGConst.Data3:
                        LoadData3();
                        break;
                    case DGConst.SmartTagDefConst.SmartTagDef:
                        LoadSmartTagDef();
                        break;
                    case "ClippingPath":
                        LoadClippingPath();
                        break;
                }

            }
            if(this.m_Shape.MasterShape !=null)
            {
                SetXFormInh();
            }

        }
        private void SetXFormInh()
        {
            if (!m_Shape.XForm.HasAngle)
            {
                m_Shape.XForm.Angle.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasFlipX)
            {
                m_Shape.XForm.FlipX.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasFlipY)
            {
                m_Shape.XForm.FlipY.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasWidth)
            {
                m_Shape.XForm.Width.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasHeight)
            {
                m_Shape.XForm.Height.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasLocPinX)
            {
                m_Shape.XForm.LocPinX.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasLocPinY)
            {
                m_Shape.XForm.LocPinY.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasPinX)
            {
                m_Shape.XForm.PinX.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasPinY)
            {
                m_Shape.XForm.PinY.Ufe.F = "Inh";
            }
            if (!m_Shape.XForm.HasResizeMode)
            {
                m_Shape.XForm.ResizeMode.Ufe.F = "Inh";
            }
        }
        
        protected override void ReadAttributes()
        {
            m_Shape.ID = XmlHelperR.ReadAttributeLong(ShapeConst.ID, m_Shape.ID);
            m_Shape.Del = XmlHelperR.ReadAttributeBool(ShapeConst.Del, m_Shape.Del);
            LoadMasterAndMasterShape();
            m_Shape.UniqueID = XmlHelperR.ReadAttributeGuid(ShapeConst.UniqueID, m_Shape.UniqueID);
            m_Shape.Name = XmlHelperR.ReadAttribute(ShapeConst.Name, m_Shape.Name);
            m_Shape.NameU = XmlHelperR.ReadAttribute(ShapeConst.NameU, m_Shape.NameU);

            if (m_Shape.Name == "" && m_Shape.NameU == "")
            {
                if (m_Shape.Master != null)
                {
                }
                else
                {
                    m_Shape.Name = "Sheet." + MiscUtils.LongToString(m_Shape.ID);
                }
            }

            string type = XmlHelperR.ReadAttribute(ShapeConst.Type, ShareConst.Empty);
            if (type != ShareConst.Empty)
                m_Shape.Type = MiscUtils.TypeValueFromString(type);

            int fillStyleID = XmlHelperR.ReadAttributeInt(ShapeConst.FillStyle, ShareConst.IntDefault_);
            int lineStyleID = XmlHelperR.ReadAttributeInt(ShapeConst.LineStyle, ShareConst.IntDefault_);
            int textStyleID = XmlHelperR.ReadAttributeInt(ShapeConst.TextStyle, ShareConst.IntDefault_);
            
            m_Shape.FillStyle = m_diagram.StyleSheets.GetStyleSheet(fillStyleID);
            m_Shape.LineStyle = m_diagram.StyleSheets.GetStyleSheet(lineStyleID);
            m_Shape.TextStyle = m_diagram.StyleSheets.GetStyleSheet(textStyleID);
        }

        

	    #endregion

		#region Private methods

        private void InitGroup()
        {
            if (m_Shape.Group != null)
            {
                //m_Shape.Group.SelectMode.Value = SelectModeValue.GroupShapeFirst;
                m_Shape.Group.SelectMode.Value = SelectModeValue.Undefined;
                m_Shape.Group.DisplayMode.Value = DisplayModeValue.Undefined;
            }
        }

        public void LoadMasterAndMasterShape()
        {
            int masterId = XmlHelperR.ReadAttributeInt(ShapeConst.Master, ShareConst.IntDefault_);
            long masterShapeId = XmlHelperR.ReadAttributeLong(ShapeConst.MasterShape, ShareConst.IntDefault_);

            if (masterId != ShareConst.IntDefault_)
            {
                if (m_ParentShape != null
                    && m_ParentShape.Master != null
                    && m_ParentShape.Master.ID == masterId
                    && masterShapeId == ShareConst.IntDefault_
                    && m_index < m_ParentShape.Master.Shapes[0].Shapes.Count)
                {
                    m_Shape.MasterShape = m_ParentShape.Master.Shapes[0].Shapes[m_index];//root shape
                }
                else
                {
                    m_Shape.Master = m_diagram.Masters.GetMaster(masterId);
                    if (m_Shape.Master != null && m_Shape.Master.Shapes.Count == 1) 
                    {
                        m_Shape.MasterShape = m_Shape.Master.Shapes[0];//root shape
                    }
                }
            }

            

            if (m_ParentShape != null && m_ParentShape.Master != null
                && masterShapeId != ShareConst.IntDefault_)
            {
                m_Shape.MasterShape = m_ParentShape.Master.Shapes.FindShape(masterShapeId);
                m_Shape.Master = m_ParentShape.Master;
            }

            if (m_Shape.MasterShape != null)
            {
                m_Shape.XForm.SetMasterValue = true;
                m_Shape.XForm.Angle.Value = m_Shape.MasterShape.XForm.Angle.Value;

                m_Shape.XForm.FlipX.Value = m_Shape.MasterShape.XForm.FlipX.Value;

                m_Shape.XForm.FlipY.Value = m_Shape.MasterShape.XForm.FlipY.Value;

                m_Shape.XForm.LocPinX.Value = m_Shape.MasterShape.XForm.LocPinX.Value;

                m_Shape.XForm.LocPinY.Value = m_Shape.MasterShape.XForm.LocPinY.Value;

                m_Shape.XForm.PinX.Value = m_Shape.MasterShape.XForm.PinX.Value;

                m_Shape.XForm.PinY.Value = m_Shape.MasterShape.XForm.PinY.Value;

                m_Shape.XForm.Width.Value = m_Shape.MasterShape.XForm.Width.Value;

                m_Shape.XForm.Height.Value = m_Shape.MasterShape.XForm.Height.Value;
        
            }
        }

        
        

        #region Load

        public void LoadConnection()
        {
            new ConnectionsMapperVsdx(m_Shape.Node,m_Shape.Connections, XmlHelperR).Load();
        }

        public void LoadLayerMem()
        {
            LoadValue(m_Shape.LayerMem.LayerMember);
        }
        public void LoadData1()
        {
            m_Shape.Data1 = XmlHelperR.ReadTextValue();
        }
        public void LoadData2()
        {
            m_Shape.Data2 = XmlHelperR.ReadTextValue();
        }
        public void LoadData3()
        {
            m_Shape.Data3 = XmlHelperR.ReadTextValue();
        }

        public void LoadClippingPath()
        {
            m_Shape.ClippingPath = XmlHelperR.ReadAttribute(VsdxConst.V, ShareConst.Empty); 
        }
        public void LoadControls()
        {
            new ControlsMapperVsdx(m_Shape.Node,m_Shape.Controls, XmlHelperR).Load();
        }

        public void LoadUsers()
        {
            new UsersMapperVsdx(m_Shape.Node, m_Shape.Users, XmlHelperR).Load();
     
        }

	    public void LoadActions()
	    {
	        new ActionsMapperVsdx(m_Shape.Node, m_Shape.Acts, XmlHelperR).Load();
	    }


        public void LoadChars()
        {
            new CharsMapperVsdx(m_Shape.Node,m_diagram, m_Shape.Chars, XmlHelperR).Load();
        }

        public void LoadGeom()
        {
            Geom geom = new Geom(this.Node);
            geom.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            new GeomMapperVsdx(geom, XmlHelperR).Load();
            GetAttributesFromMaster(geom);
            m_Shape.Geoms.Add(geom);
        }

        public void GetAttributesFromMaster(Geom geom)
        {
            if (m_Shape.MasterShape != null)
            {
                Geom masterGeom = m_Shape.MasterShape.Geoms.GetGeom(geom.IX);
                if (masterGeom != null)
                {
                    geom.NoFill.Value = !geom.NoFill.IsDefault ?
                        geom.NoFill.Value : masterGeom.NoFill.Value;
                    geom.NoLine.Value = !geom.NoLine.IsDefault ?
                        geom.NoLine.Value : masterGeom.NoLine.Value;
                    geom.NoQuickDrag.Value = !geom.NoQuickDrag.IsDefault ?
                        geom.NoQuickDrag.Value : masterGeom.NoQuickDrag.Value;
                    geom.NoShow.Value = !geom.NoShow.IsDefault ?
                        geom.NoShow.Value : masterGeom.NoShow.Value;
                    geom.NoSnap.Value = !geom.NoSnap.IsDefault ?
                        geom.NoSnap.Value : masterGeom.NoSnap.Value;
                }
            }
        }

        public void LoadShapes()
        {
            new ShapesMapperVsdx(m_Shape, m_diagram,m_Shape.Shapes, XmlHelperR).Load();
        }

        public void LoadHyperlinks()
        {
            new HyperlinksMapperVsdx(m_Shape.Node,m_Shape.Hyperlinks, XmlHelperR).Load();
        }
       

        public void LoadTabs()
        {
            new TabsMapperVsdx(m_Shape.Node,m_Shape.TabsCollection, XmlHelperR).Load();
        }
        public void LoadScratch()
        {
            new ScratchMapperVsdx(m_Shape.Node, m_Shape.Scratchs, XmlHelperR).Load();
        }
        public void LoadText()
        {
            new TextMapperVsdx(m_Shape, XmlHelperR).Load();
            m_Shape.HasText = true;
        }
        public void LoadParas()
        {
            new ParasMapperVsdx(m_Shape.Node, m_Shape.Paras,m_diagram, XmlHelperR).Load();
        }
        public void LoadFields()
        {
            new FieldsMapperVsdx(m_Shape.Node, m_Shape.Fields, XmlHelperR).Load();
        }

        public void LoadForeignData()
        {
            new ForeignDataMapperVsdx(m_Shape.ForeignData, XmlHelperR).Load();

        }
        public void LoadSmartTagDef()
        {
            new SmartTagDefsMapperVsdx(this.Node, m_Shape.SmartTagDefs, XmlHelperR).Load();
        }
        public void LoadLcProps()
        {
            NullableBool isText = new NullableBool();
            NullableString element = new NullableString();
            while (XmlHelperR.ReadTextOrElement(isText, element, "Property"))
            {
                //skip the whole element
            }
        }
        public void LoadProps()
        {
            new PropsMapperVsdx(m_Shape.Node, m_Shape.Props, XmlHelperR).Load();
        }
        
        #endregion


        #endregion
    }
}
