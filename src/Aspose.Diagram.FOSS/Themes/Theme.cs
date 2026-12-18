using System;
using System.Drawing;
using System.IO.Compression;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Dynamic theme defines properties that specify properties for color, font, fill, line properties, and effect.
    /// </summary>
    internal class Theme
    {
        #region Private fields

        private Node m_Node;
        private string m_name;
        private int m_SchemeID;
        private Guid m_SchemeGUID;
        private ColorScheme m_ColorScheme;
        private FontScheme m_FontScheme;
        private EffectScheme m_EffectScheme;
        private EffectScheme m_ConnectorScheme;
        private VariationStyleSchemeLst m_VariationStyleSchemes;

        private FillStylesCollection m_FillStyles;
        private FontStylesGroup m_FontStylesGroup;
        private LineStyles m_LineStyles;
        private ZipArchive m_KeepZip;
        internal String m_KeepFn;
        #endregion

        #region Public Constructors 
        
        public Theme(Node parent)
		{
            m_Node = new ThemeNode(this, parent);
            Init();
		}

        private void Init()
        {
            m_ColorScheme = new ColorScheme(Node);
            m_FontScheme = new FontScheme(Node);
            m_EffectScheme = new EffectScheme(Node, VsdxConst.Themes.EffectScheme);
            m_ConnectorScheme = new EffectScheme(Node, VsdxConst.Themes.ConnectorScheme);
            m_VariationStyleSchemes = new VariationStyleSchemeLst(Node);
            m_FillStyles = new FillStylesCollection(Node);
            m_FontStylesGroup = new FontStylesGroup(Node);
            m_LineStyles = new LineStyles(Node);
        }

		#endregion

        #region Public properties
        public ZipArchive KeepZip
        {
            get { return m_KeepZip; }
            set { m_KeepZip = value; }
        }

        public string Name
        {
            get { return m_name; }
            set { m_name = value; }
        }

        public int SchemeID
        {
            get { return m_SchemeID; }
            set { m_SchemeID = value; }
        }

        public Guid SchemeGUID
        {
            get { return m_SchemeGUID; }
            set { m_SchemeGUID = value; }
        }

        public ColorScheme ColorScheme
        {
            get { return m_ColorScheme; }
        }

        public FontScheme FontScheme
        {
            get { return m_FontScheme; }
        }

        public EffectScheme EffectScheme
        {
            get { return m_EffectScheme; }
        }

        public EffectScheme ConnectorScheme
        {
            get { return m_ConnectorScheme; }
        }

        public VariationStyleSchemeLst VariationStyleSchemes
        {
            get { return m_VariationStyleSchemes; }
        }

        public FillStylesCollection FillStyles
        {
            get { return m_FillStyles; }
        }
        public FontStylesGroup FontStylesGroup
        {
            get { return m_FontStylesGroup; }
        }
        public LineStyles LineStyles
        {
            get { return m_LineStyles; }
        }

        #endregion Public properties

        #region Public methods
        public void Copy(Theme source)
        {
            this.m_ColorScheme = source.ColorScheme;
            this.m_ConnectorScheme = source.m_ConnectorScheme;
            this.m_EffectScheme = source.m_EffectScheme;
            this.m_FontScheme = source.m_FontScheme;
            this.m_SchemeID = source.m_SchemeID;
            this.m_VariationStyleSchemes = source.m_VariationStyleSchemes;
            this.m_FillStyles = new FillStylesCollection(Node);
            foreach(FillProps fp in source.FillStyles)
            {
                this.FillStyles.Add(fp);
            }

        }
        
        public void SetFontProp(Char charNode, ThemeProps themeProps, bool isConnector)
        {
            SetFontPropByVariatoinStyle(charNode, themeProps.QuickStyleFontMatrix.Value,
                themeProps.VariationStyleIndex.Value, isConnector);
         
        }

      
        internal static void SetPresetTheme(ThemeProps themeProps, PresetThemeValue themeValue)
        {
            int value = (int)themeValue;
            themeProps.ThemeIndex.Value = value;
            themeProps.ColorSchemeIndex.Value = value;
            themeProps.EffectSchemeIndex.Value = value;
            themeProps.ConnectorSchemeIndex.Value = value;
            themeProps.FontSchemeIndex.Value = value;

        }
        internal static void SetPresetThemeVariant(ThemeProps themeProps, PresetThemeVariantValue variantValue)
        {
            int value = (int)variantValue;
            themeProps.VariationColorIndex.Value = value;
            themeProps.VariationStyleIndex.Value = value;
        }
        internal static void SetPresetThemeQuickStyle(ThemeProps themeProps, PresetQuickStyleValue quickStyleValue)
        {
            int value = (int)quickStyleValue;
            themeProps.QuickStyleLineColor.Value = value;
            themeProps.QuickStyleFillColor.Value = value;
            themeProps.QuickStyleShadowColor.Value = value;
            themeProps.QuickStyleFontColor.Value = value;
            themeProps.QuickStyleLineMatrix.Value = value;
            themeProps.QuickStyleFillMatrix.Value = value;
            themeProps.QuickStyleEffectsMatrix.Value = value;
            themeProps.QuickStyleFontMatrix.Value = value;
        }
        internal static void SetPresetThemeStyleMatrics(Shape shape, PresetStyleMatricsValue styleMatrics, PresetColorMatricsValue colorMatrics)
        {
            ThemeProps themeProps = shape.ThemeProps;
            int colorIndex = (int)colorMatrics;
            int styleIndex = (int)styleMatrics;
            if (IsConnector(shape) && styleIndex > 3)
                styleIndex = 1;// 1 or 0? need research later
            themeProps.QuickStyleLineColor.Value = colorIndex;
            themeProps.QuickStyleFillColor.Value = colorIndex;
            themeProps.QuickStyleShadowColor.Value = colorIndex;
            themeProps.QuickStyleFontColor.Value = colorIndex;
            themeProps.QuickStyleLineMatrix.Value = styleIndex;
            themeProps.QuickStyleFillMatrix.Value = styleIndex;
            themeProps.QuickStyleEffectsMatrix.Value = styleIndex;
            themeProps.QuickStyleFontMatrix.Value = styleIndex;
        }
        /// <summary>
        /// This methed used to check if object shape could apply connector scheme.
        /// For situations are more wild than Shape::IsConnector() limitted.
        /// </summary>
        /// <param name="shape"></param>
        /// <returns></returns>
        internal static bool IsConnector(Shape shape)
        {
            bool isOneD = shape.OneD || (shape.MasterShape != null && shape.MasterShape.OneD);
            User user = shape.Users.GetUserByName("msvShapeCategories");
            bool isUserConnector = user != null && user.Value.Val == "Connecting Object";
            return isUserConnector || isOneD || shape.IsConnector();
        }
        internal static string GetThemeTemplateName(int themeIndex)
        {
            return "Aspose.Diagram.PresetTheme" + themeIndex + ".xml";
        }
        #endregion Public methods

        #region Private methods

        private void SetFontPropByVariatoinStyle(Char charNode,
            int fontMatrix, int styleIndex, bool isConnector)
        {
            int deduction = fontMatrix >= 100 ? 100 : 0;
            deduction = fontMatrix >= 200 ? 200 : deduction;
            fontMatrix = fontMatrix - deduction;

            VariationStyleScheme varStyleSheme = this.VariationStyleSchemes.IsExist(fontMatrix)
                ? this.VariationStyleSchemes[fontMatrix] : this.VariationStyleSchemes[0];
            VarStyle varStyle = varStyleSheme.VarStyles.IsExist(styleIndex)
                ? varStyleSheme.VarStyles[styleIndex] : varStyleSheme.VarStyles[0];
            int fontId = varStyle.FontIdx;
            FontProps fontProps = null;

            if (isConnector)
            {
                if (this.FontStylesGroup.ConnectorFontStyles.IsExist(fontId - 1))
                {
                    fontProps = this.FontStylesGroup.ConnectorFontStyles[fontId - 1];
                }
                else
                {
                    fontProps = this.FontStylesGroup.FontStyles[fontId - 1];
                }
            }
            else
            {
                fontProps = this.FontStylesGroup.FontStyles[fontId - 1];
            }
            if (fontProps.RgbClr != Color.Empty)
            {
                charNode.Color.Value = MiscUtils.ColorToString(fontProps.RgbClr);
            }
            else
            {
                Color fontColor = this.GetColorBySheme(fontProps.SchemeColor.SchemeClr);
                charNode.Color.Value = MiscUtils.ColorToString(fontColor);
            }
        }

        
        
        private Color GetColorBySheme(SchemeColorValue colorValue)
        {
            switch (colorValue)
            {
                case SchemeColorValue.Accent1:
                    return this.ColorScheme.Accent1;
                case SchemeColorValue.Accent2:
                    return this.ColorScheme.Accent2;
                case SchemeColorValue.Accent3:
                    return this.ColorScheme.Accent3;
                case SchemeColorValue.Accent4:
                    return this.ColorScheme.Accent4;
                case SchemeColorValue.Accent5:
                    return this.ColorScheme.Accent5;
                case SchemeColorValue.Accent6:
                    return this.ColorScheme.Accent6;
                case SchemeColorValue.Bg1:
                case SchemeColorValue.Bg2:
                    return this.ColorScheme.Bkgnd;
                case SchemeColorValue.Dk1:
                    return this.ColorScheme.Dk1;
                case SchemeColorValue.Dk2:
                    return this.ColorScheme.Dk2;
                case SchemeColorValue.FolHlink:
                    return this.ColorScheme.FolHlink;
                case SchemeColorValue.Hlink:
                    return this.ColorScheme.Hlink;
                case SchemeColorValue.Lt1:
                    return this.ColorScheme.Lt1;
                case SchemeColorValue.Lt2:
                    return this.ColorScheme.Lt2;
                case SchemeColorValue.PhClr:
                    return this.GetDiagram().Colors[0].Color;
                case SchemeColorValue.Tx1:
                case SchemeColorValue.Tx2:
                default:
                    return Color.Empty;
            }
        }

        private Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
                (Diagram.DiagramNode)this.Node.Parent.Parent;
            return (Diagram)diagramNode.Obj;
        }

        #endregion Private methods

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return false;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.Theme; }
        }

        internal class ThemeNode : Node
        {
            #region Private fields
            private Theme m_obj;
            #endregion

            #region Public Constructors
            internal ThemeNode(Theme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ThemeNode(Theme obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.SchemeID);
            }
            #endregion
        }
        #endregion
    }
}
