namespace Aspose.Diagram
{
    internal class VsdxConst
    {
        public const string Themed = "Themed";
        public const string Themeval = "THEMEVAL()";
        public const string CommentEntry = "CommentEntry";
        public const string Cell = "Cell";
        public const string N = "N";
        public const string LocalName = "LocalName";
        public const string T = "T";
        public const string Row = "Row";
        public const string Section = "Section";
        public const string V = "V";
        public const string U = "U";
        public const string E = "E";

        public const string DocCoreProperties = "coreProperties";
        public const string DocProperties = "Properties";

        public const string Rel = "Rel";
        public const string RelId = "r:id";

        public const string StringTrue = "true";
        public const string StringFalse = "false";

        public const string VbaProject = "http://schemas.microsoft.com/office/2006/relationships/vbaProject";
        public const string Validation = "http://schemas.microsoft.com/visio/2010/relationships/validation";
        public const string DataConnections = "http://schemas.microsoft.com/visio/2010/relationships/connections";
        public const string DataRecordSets = "http://schemas.microsoft.com/visio/2010/relationships/recordsets";
        internal class OpcPartName
        {
            public const string VisioDocument = "/visio/document.xml";
            public const string DocProperties = "/docProps/app.xml";
            public const string DocCoreProperties = "/docProps/core.xml";
            public const string DocCustomProperties = "/docProps/custom.xml";
            public const string Masters = "/visio/masters/masters.xml";
            public const string Pages = "/visio/pages/pages.xml";
            public const string Thumbnail = "/docProps/thumbnail.emf";
            public const string Comments = "/visio/comments.xml";
            public const string Windows = "/visio/windows.xml";
            public const string Solutions = "/visio/solutions/solutions.xml";
            public const string Connections = "/visio/data/connections.xml";
            public const string Recordsets = "/visio/data/recordsets.xml";
            public const string Validation = "/visio/validation.xml";
            public const string CustomUI = "/visio/customUI/customUI1.xml";
            public const string VbaProject = "/visio/vbaProject.bin";
            public const string VbaProjectSignature = "/visio/vbaProjectSignature.bin";
            public const string VbaProjectSignatureAgile = "/visio/vbaProjectSignatureAgile.bin";
        }
        internal class OpcPartContentType
        {
            public const string Theme = "application/vnd.openxmlformats-officedocument.theme+xml";
        }

        internal class Themes
        {
            public const string Theme = "theme";
            public const string Name = "name";
            public const string ClrScheme = "clrScheme";
            public const string VariationClrScheme = "variationClrScheme";
            public const string FontScheme = "fontScheme";
            public const string EffectScheme = "fmtScheme";
            public const string ConnectorScheme = "fmtConnectorScheme";
            public const string EffectSchemeEx = "fmtSchemeEx";
            public const string ConnectorSchemeEx = "fmtConnectorSchemeEx";
            public const string ThemeScheme = "themeScheme";

            public const string SchemeID = "schemeID";
            public const string SchemeGuid = "schemeGUID";
            public const string SchemeEnum = "schemeEnum";

            #region Colors
            public const string VarColor1 = "varColor1";
            public const string VarColor2 = "varColor2";
            public const string VarColor3 = "varColor3";
            public const string VarColor4 = "varColor4";
            public const string VarColor5 = "varColor5";
            public const string VarColor6 = "varColor6";
            public const string VarColor7 = "varColor7";

            public const string Dk1 = "dk1";
            public const string Lt1 = "lt1";
            public const string Dk2 = "dk2";
            public const string Lt2 = "lt2";
            public const string Accent1 = "accent1";
            public const string Accent2 = "accent2";
            public const string Accent3 = "accent3";
            public const string Accent4 = "accent4";
            public const string Accent5 = "accent5";
            public const string Accent6 = "accent6";
            public const string Hlink = "hlink";
            public const string FolHlink = "folHlink";
            public const string Bkgnd = "bkgnd";

            public const string SrgbClr = "srgbClr";
            public const string ScrgbClr = "scrgbClr";
            public const string HslClr = "hslClr";
            public const string SysClr = "sysClr";
            public const string PrstClr = "prstClr";

            public const string GsLst = "gsLst";
            public const string Gs = "gs";
            public const string Lin = "lin";
            public const string Flip = "flip";
            public const string Pos = "pos";
            public const string Ang = "ang";
            public const string Scaled = "scaled";
            public const string TileRect = "tileRect";
            public const string FgClr = "fgClr";
            public const string BgClr = "bgClr";
            public const string PrstDash = "prstDash";
            #endregion Colors

            #region Fonts
            public const string Font = "font";
            public const string MajorFont = "majorFont";
            public const string MinorFont = "minorFont";
            public const string Script = "script";
            public const string Typeface = "typeface";

            public const string Latin = "latin";
            public const string Ea = "ea";
            public const string Cs = "cs";

            #endregion Fonts

            #region Line
            public const string Ln = "ln";
            public const string W = "w";
            public const string Cap = "cap";
            public const string Cmpd = "cmpd";
            public const string LineStyleLst = "lnStyleLst";
            #endregion Line

            #region Fill
            public const string SolidFill = "solidFill";
            public const string GradFill = "gradFill";
            public const string BlipFill = "blipFill";
            public const string GrpFill = "grpFill";
            public const string NoFill = "noFill";
            public const string PattFill = "pattFill";
            public const string FillStyleLst = "fillStyleLst";
            public const string BgFillStyleLst = "bgFillStyleLst";
            #endregion Fill

            #region Effect
            public const string EffectStyleLst = "effectStyleLst";
            public const string EffectStyle = "effectStyle";
            public const string EffectLst = "effectLst";

            public const string OuterShdw = "outerShdw";
            public const string BlurRad = "blurRad";
            public const string Dist = "dist";
            public const string Dir = "dir";
            public const string Algn = "algn";
            public const string RotWithShape = "rotWithShape";
            public const string Kx = "kx";
            public const string Ky = "ky";
            public const string Sx = "sx";
            public const string Sy = "sy";
            public const string InnerShdw = "innerShdw";
            public const string Reflection = "reflection";
            public const string FadeDir = "fadeDir";
            public const string StA = "stA";
            public const string EndA = "endA";
            public const string StPos = "stPos";
            public const string EndPos = "endPos";
            #endregion Effect

            #region VariationStyleScheme

            public const string VariationStyleSchemeLst = "variationStyleSchemeLst";
            public const string VariationStyleScheme = "variationStyleScheme";
            public const string VarStyle = "varStyle";
            public const string Embellishment = "embellishment";
            public const string FillIdx = "fillIdx";
            public const string LineIdx = "lineIdx";
            public const string EffectIdx = "effectIdx";
            public const string FontIdx = "fontIdx";

            public const string FillProps = "fillProps";
            public const string Pattern = "pattern";
            public const string FillStyles = "fillStyles";

            public const string FontStylesGroup = "fontStylesGroup";
            public const string ConnectorFontStyles = "connectorFontStyles";
            public const string FontStyles = "fontStyles";
            public const string FontProps = "fontProps";
            public const string Style = "style";

            public const string LineStyle = "lineStyle";
            public const string LineEx = "lineEx";
            public const string FmtSchemeLineStyles = "fmtSchemeLineStyles";
            public const string FmtConnectorSchemeLineStyles = "fmtConnectorSchemeLineStyles";
            public const string LineStyles = "lineStyles";

            public const string Rndg = "rndg";
            public const string Start = "start";
            public const string StartSize = "startSize";
            public const string End = "end";
            public const string EndSize = "endSize";
            
            //public const string FontIdx = "fontIdx";


            #endregion VariationStyleScheme

            public const string SchemeColor = "schemeClr";
            public const string Val = "val";
            public const string Alpha = "alpha";
            public const string SatMod = "satMod";
            public const string LumMod = "lumMod";
            public const string Shade = "shade";
            public const string Tint = "tint";
            public const string VariationClrSchemeLst = "variationClrSchemeLst";
        }

        internal class ThemeProps
        {
            public const string ThemeProp = "ThemeProps";
            public const string ThemeIndex = "ThemeIndex";
            public const string ColorSchemeIndex = "ColorSchemeIndex";
            public const string ConnectorSchemeIndex = "ConnectorSchemeIndex";
            public const string EffectSchemeIndex = "EffectSchemeIndex";
            public const string FontSchemeIndex = "FontSchemeIndex";

            public const string QuickStyleLineColor = "QuickStyleLineColor";
            public const string QuickStyleFillColor = "QuickStyleFillColor";
            public const string QuickStyleShadowColor = "QuickStyleShadowColor";
            public const string QuickStyleFontColor = "QuickStyleFontColor";
            public const string QuickStyleLineMatrix = "QuickStyleLineMatrix";
            public const string QuickStyleFillMatrix = "QuickStyleFillMatrix";
            public const string QuickStyleEffectsMatrix = "QuickStyleEffectsMatrix";
            public const string QuickStyleFontMatrix = "QuickStyleFontMatrix";
            public const string QuickStyleType = "QuickStyleType";
            public const string QuickStyleVariation = "QuickStyleVariation";
            public const string VariationColorIndex = "VariationColorIndex";
            public const string VariationStyleIndex = "VariationStyleIndex";

            public const string SketchSeed = "SketchSeed";
            public const string SketchEnabled = "SketchEnabled";
            public const string SketchAmount = "SketchAmount";
            public const string SketchLineWeight = "SketchLineWeight";
            public const string SketchLineChange = "SketchLineChange";
            public const string SketchFillChange = "SketchFillChange";

        }


        internal class Comments
        {
            public const string Comment = "Comments";
            public const string AuthorID = "AuthorID";
            public const string PageID = "PageID";
            public const string ShapeID = "ShapeID";
            public const string Date = "Date";
            public const string EditDate = "EditDate";
            public const string CommentID = "CommentID";
            public const string AutoCommentType = "AutoCommentType";
            public const string ShowCommentTags = "ShowCommentTags";
            public const string CommentList = "CommentList";
            public const string AuthorList = "AuthorList";
            public const string AuthorEntry = "AuthorEntry";
        }

    }
}
