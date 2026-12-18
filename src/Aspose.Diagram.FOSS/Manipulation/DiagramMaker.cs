namespace Aspose.Diagram.Manipulation
{
    /// <summary>
    /// This class provides filling an empty diagram with default values.
    /// </summary>
    internal class DiagramMaker
    {
        public static void FillDiagramDefaultValues(Diagram diagram)
        {
            diagram.DocumentSheet.NameU = "TheDoc";
            diagram.DocumentSheet.Name = "TheDoc";
            diagram.Version = "201";
            SetDefaultStyle(diagram);
            SetColors(diagram.Colors);
            SetFonts(diagram);
            CreateOnePage(diagram);
        }
        
        private static void SetDefaultStyle(Diagram diagram)
        {
            AddNoStyleStyleSheet(diagram);
            AddTextOnlyStyleSheet(diagram);
            AddNoneStyleSheet(diagram);
            AddNormalStyleSheet(diagram);
            AddGuideStyleSheet(diagram);
            SetFillLineTextStyleSheet(diagram);
        }

        private static void AddNoStyleStyleSheet(Diagram diagram)
        {
            StyleSheet styleSheet = new StyleSheet(diagram.StyleSheets.Node);
            styleSheet.Name = "No Style";
            styleSheet.NameU = "No Style";
            styleSheet.StyleProp.EnableFillProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableLineProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableTextProps.Value = BOOL.True;

            styleSheet.Event.EventDblClick.Value = 0;
            styleSheet.Event.EventDblClick.Ufe.F = BinConst.NoFormula;
            styleSheet.Event.EventDrop.Value = 0;
            styleSheet.Event.EventDrop.Ufe.F = BinConst.NoFormula;
            styleSheet.Event.EventMultiDrop.Value = 0;
            styleSheet.Event.EventMultiDrop.Ufe.F = BinConst.NoFormula;
            styleSheet.Event.EventXFMod.Value = 0;
            styleSheet.Event.EventXFMod.Ufe.F = BinConst.NoFormula;
            styleSheet.Event.TheData.Value = 0;
            styleSheet.Event.TheData.Ufe.F = BinConst.NoFormula;
            styleSheet.Event.TheText.Value = 0;
            styleSheet.Event.TheText.Ufe.F = BinConst.NoFormula;

            styleSheet.Group.DisplayMode.Value = DisplayModeValue.DisplaysShapeFrontMemberShapes;
            styleSheet.Group.IsSnapTarget.Value = BOOL.True;
            styleSheet.Group.IsTextEditTarget.Value = BOOL.True;
            styleSheet.Group.SelectMode.Value = SelectModeValue.GroupShapeFirst;

            styleSheet.Image.Blur.Value = 0;
            styleSheet.Image.Brightness.Value = 0.5;
            styleSheet.Image.Contrast.Value = 0.5;
            styleSheet.Image.Denoise.Value = 0;
            styleSheet.Image.Gamma.Value = 1;
            styleSheet.Image.Sharpen.Value = 0;
            styleSheet.Image.Transparency.Value = 0;

            styleSheet.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;
            styleSheet.Layout.ConLineJumpCode.Value = ConLineJumpCodeValue.PageDefault;
            styleSheet.Layout.ConLineJumpDirX.Value = ConLineJumpDirXValue.PageDefault;
            styleSheet.Layout.ConLineJumpDirY.Value = ConLineJumpDirYValue.PageDefault;
            styleSheet.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.PageDefault;
            styleSheet.Layout.ConLineRouteExt.Value = ConLineRouteExtValue.PageDefault;
            styleSheet.Layout.DisplayLevel.Value = 0;
            styleSheet.Layout.ShapeFixedCode.Value = 0;
            styleSheet.Layout.ShapePlaceFlip.Value = ShapePlaceFlipValue.UsePageDefault;
            styleSheet.Layout.ShapePlaceStyle.Value = ShapePlaceStyleValue.PlaceDefault;
            styleSheet.Layout.ShapePlowCode.Value = ShapePlowCodeValue.UsePageDefault;
            styleSheet.Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.PageDefault;

            styleSheet.Misc.BegTrigger.Value = 0;
            styleSheet.Misc.Calendar.Value = CalendarValue.Western;
            styleSheet.Misc.DropOnPageScale.Value = 1;
            styleSheet.Misc.DynFeedback.Value = DynFeedbackValue.RemainStraight;
            styleSheet.Misc.EndTrigger.Value = 0;
            styleSheet.Misc.GlueType.Value = GlueTypeValue.AllowDynamicGlueForDynamicConnector;
            styleSheet.Misc.LangID.Value = 1033;
            styleSheet.Misc.ObjType.Value = ObjTypeValue.DrawingContext;
            styleSheet.Misc.WalkPreference.Value = WalkPreferenceValue.SideToSideConnections;

            styleSheet.PageLayout.AvenueSizeX.Value = 0.29527559055118108;
            styleSheet.PageLayout.AvenueSizeY.Value = 0.29527559055118108;
            styleSheet.PageLayout.BlockSizeX.Value = 0.19685039370078738;
            styleSheet.PageLayout.BlockSizeY.Value = 0.19685039370078738;
            styleSheet.PageLayout.LineAdjustFrom.Value = LineAdjustFromValue.UnrelatedLines;
            styleSheet.PageLayout.LineAdjustTo.Value = LineAdjustToValue.RoutingStyleDefault;
            styleSheet.PageLayout.LineJumpCode.Value = LineJumpCodeValue.HorizontalLines;
            styleSheet.PageLayout.LineJumpFactorX.Value = 0.66666666666667;
            styleSheet.PageLayout.LineJumpFactorY.Value = 0.66666666666667;
            styleSheet.PageLayout.LineJumpStyle.Value = LineJumpStyleValue.Default;
            styleSheet.PageLayout.LineRouteExt.Value = LineRouteExtValue.Default;
            styleSheet.PageLayout.LineToLineX.Value = 0.098425196850393692;
            styleSheet.PageLayout.LineToLineY.Value = 0.098425196850393692;
            styleSheet.PageLayout.LineToNodeX.Value = 0.098425196850393692;
            styleSheet.PageLayout.LineToNodeY.Value = 0.098425196850393692;
            styleSheet.PageLayout.PageLineJumpDirX.Value = PageLineJumpDirXValue.DefaultUp;
            styleSheet.PageLayout.PageLineJumpDirY.Value = PageLineJumpDirYValue.Defaultleft;
            styleSheet.PageLayout.PlaceDepth.Value = PlaceDepthValue.PageDefault;
            styleSheet.PageLayout.PlaceFlip.Value = PlaceFlipValue.DefaultNoFlip;
            styleSheet.PageLayout.PlaceStyle.Value = PlaceStyleValue.DefaultRadial;
            styleSheet.PageLayout.RouteStyle.Value = RouteStyleValue.DefaultRightAngle;

            styleSheet.PrintProps.PageBottomMargin.Value = 0.25;
            styleSheet.PrintProps.PageLeftMargin.Value = 0.25;
            styleSheet.PrintProps.PageRightMargin.Value = 0.25;
            styleSheet.PrintProps.PageTopMargin.Value = 0.25;
            styleSheet.PrintProps.PagesX.Value = 1;
            styleSheet.PrintProps.PagesY.Value = 1;
            styleSheet.PrintProps.PaperKind.Value = 9;
            styleSheet.PrintProps.PaperSource.Value = 7;
            styleSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
            styleSheet.PrintProps.ScaleX.Value = 1;
            styleSheet.PrintProps.ScaleY.Value = 1;

            styleSheet.Protection.LockBegin.Value = BOOL.False;

            styleSheet.RulerGrid.XGridDensity.Value = GridDensityValue.Fine;
            styleSheet.RulerGrid.XGridOrigin.Value = 0;
            styleSheet.RulerGrid.XGridSpacing.Value = 0;
            styleSheet.RulerGrid.XRulerDensity.Value = RulerDensityValue.Fine;
            styleSheet.RulerGrid.XRulerOrigin.Value = 0;
            styleSheet.RulerGrid.YGridDensity.Value = GridDensityValue.Fine;
            styleSheet.RulerGrid.YGridOrigin.Value = 0;
            styleSheet.RulerGrid.YGridSpacing.Value = 0;
            styleSheet.RulerGrid.YRulerDensity.Value = RulerDensityValue.Fine;
            styleSheet.RulerGrid.YRulerOrigin.Value = 0;

            styleSheet.Line.LineWeight.Value = 0.01;
            styleSheet.Line.LineColor.Value = "0";
            styleSheet.Line.LinePattern.Value = LinePatternValue.Solid;
            styleSheet.Line.Rounding.Value = 0;
            styleSheet.Line.EndArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.BeginArrow.Value = 0;
            styleSheet.Line.EndArrow.Value = 0;
            styleSheet.Line.LineCap.Value = 0;
            styleSheet.Line.BeginArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.LineColorTrans.Value = 0;

            styleSheet.Fill.FillForegnd.Value = "1";
            styleSheet.Fill.FillBkgnd.Value = "0";
            styleSheet.Fill.FillPattern.Value = 1;
            styleSheet.Fill.ShdwForegnd.Value = "0";
            styleSheet.Fill.ShdwBkgnd.Value = "1";
            styleSheet.Fill.ShdwPattern.Value = 0;
            styleSheet.Fill.FillForegndTrans.Value = 0;
            styleSheet.Fill.FillBkgndTrans.Value = 0;
            styleSheet.Fill.ShdwForegndTrans.Value = 0;
            styleSheet.Fill.ShdwBkgndTrans.Value = 0;
            styleSheet.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.UsePage;
            styleSheet.Fill.ShapeShdwOffsetX.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetY.Value = 0;
            styleSheet.Fill.ShapeShdwObliqueAngle.Value = 0;
            styleSheet.Fill.ShapeShdwScaleFactor.Value = 1;

            styleSheet.TextBlock.LeftMargin.Value = 0;
            styleSheet.TextBlock.RightMargin.Value = 0;
            styleSheet.TextBlock.TopMargin.Value = 0;
            styleSheet.TextBlock.BottomMargin.Value = 0;
            styleSheet.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;
            styleSheet.TextBlock.TextBkgnd.Value = "0";
            styleSheet.TextBlock.DefaultTabStop.Value = 0.5905511811023622;
            styleSheet.TextBlock.TextDirection.Value = 0;
            styleSheet.TextBlock.TextBkgndTrans.Value = 0;

            Char currentChar = new Char();
            currentChar.AsianFont.Value = 0;
            currentChar.Case.Value = CaseValue.NormalCase;
            currentChar.ColorTrans.Value = 0;
            currentChar.ComplexScriptFont.Value = 0;
            currentChar.ComplexScriptSize.Value = -1;
            currentChar.Letterspace.Value = 0;
            currentChar.Font.Value = 3;
            currentChar.Color.Value = "0";
            currentChar.Style.Value = 0;
            currentChar.FontScale.Value = 1;
            currentChar.Size.Value = 0.1666666666666667;
            currentChar.LangID.Value = 1033;

            currentChar.IX = styleSheet.Chars.Add(currentChar);

            Para para = new Para();
            para.Bullet.Value = BulletValue.None;
            para.BulletFont.Value = 0;
            para.BulletFontSize.Value = -1;
            para.IndFirst.Value = 0;
            para.IndLeft.Value = 0;
            para.IndRight.Value = 0;
            para.SpLine.Value = -1.2;
            para.HorzAlign.Value = HorzAlignValue.Center;
            para.LocalizeBulletFont.Value = LocalizeFontValue.LocalizeFontOnlyArialSymbol;
            para.SpAfter.Value = 0;
            para.SpBefore.Value = 0;
            para.TextPosAfterBullet.Value = 0;


            para.IX = styleSheet.Paras.Add(para);

            styleSheet.ID = diagram.StyleSheets.Add(styleSheet);
        }
        private static void AddTextOnlyStyleSheet(Diagram diagram)
        {
            StyleSheet styleSheet = new StyleSheet(diagram.StyleSheets.Node);
            styleSheet.Name = "Text Only";
            styleSheet.NameU = "Text Only";
            styleSheet.StyleProp.EnableFillProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableLineProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableTextProps.Value = BOOL.True;

            styleSheet.Fill.FillForegnd.Value = "1";
            styleSheet.Fill.FillForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgnd.Value = "0";
            styleSheet.Fill.FillBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillPattern.Value = 1;
            styleSheet.Fill.FillPattern.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwForegnd.Value = "0";
            styleSheet.Fill.ShdwForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgnd.Value = "1";
            styleSheet.Fill.ShdwBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwPattern.Value = 0;
            styleSheet.Fill.ShdwPattern.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillForegndTrans.Value = 0;
            styleSheet.Fill.FillForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgndTrans.Value = 0;
            styleSheet.Fill.FillBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwForegndTrans.Value = 0;
            styleSheet.Fill.ShdwForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgndTrans.Value = 1;
            styleSheet.Fill.ShdwBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.UsePage;
            styleSheet.Fill.ShapeShdwType.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetX.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetX.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetY.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetY.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwObliqueAngle.Value = 0;
            styleSheet.Fill.ShapeShdwObliqueAngle.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwScaleFactor.Value = 0;
            styleSheet.Fill.ShapeShdwScaleFactor.Ufe.F = BinConst.Inh;

            styleSheet.Line.LineWeight.Value = 0.01;
            styleSheet.Line.LineWeight.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineColor.Value = "0";
            styleSheet.Line.LineColor.Ufe.F = BinConst.Inh;
            styleSheet.Line.LinePattern.Value = LinePatternValue.Solid;
            styleSheet.Line.LinePattern.Ufe.F = BinConst.Inh;
            styleSheet.Line.Rounding.Value = 0;
            styleSheet.Line.Rounding.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.EndArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrow.Value = 0;
            styleSheet.Line.BeginArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrow.Value = 0;
            styleSheet.Line.EndArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineCap.Value = 0;
            styleSheet.Line.LineCap.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.BeginArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineColorTrans.Value = 0;
            styleSheet.Line.LineColorTrans.Ufe.F = BinConst.Inh;

            styleSheet.TextBlock.LeftMargin.Value = 0;
            styleSheet.TextBlock.RightMargin.Value = 0;
            styleSheet.TextBlock.TopMargin.Value = 0;
            styleSheet.TextBlock.BottomMargin.Value = 0;
            styleSheet.TextBlock.VerticalAlign.Value = VerticalAlignValue.Top;
            styleSheet.TextBlock.TextBkgnd.Value = "0";
            styleSheet.TextBlock.DefaultTabStop.Value = 0.590551181102362;
            styleSheet.TextBlock.DefaultTabStop.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextDirection.Value = TextDirectionValue.Horizontal;
            styleSheet.TextBlock.TextBkgndTrans.Value = 0;

            Para para = new Para();
            para.Bullet.Value = BulletValue.None;
            para.Bullet.Ufe.F = BinConst.Inh;
            para.BulletFont.Value = 0;
            para.BulletFont.Ufe.F = BinConst.Inh;
            para.BulletFontSize.Value = -1;
            para.BulletFontSize.Ufe.F = BinConst.Inh;
            para.IndFirst.Value = 0;
            para.IndFirst.Ufe.F = BinConst.Inh;
            para.IndLeft.Value = 0;
            para.IndLeft.Ufe.F = BinConst.Inh;
            para.IndRight.Value = 0;
            para.IndRight.Ufe.F = BinConst.Inh;
            para.SpLine.Value = -1.2;
            para.SpLine.Ufe.F = BinConst.Inh;
            para.HorzAlign.Value = HorzAlignValue.LeftAlign;
            para.LocalizeBulletFont.Value = LocalizeFontValue.LocalizeFontOnlyArialSymbol;
            para.SpAfter.Value = 0;
            para.SpAfter.Ufe.F = BinConst.Inh;
            para.SpBefore.Value = 0;
            para.SpBefore.Ufe.F = BinConst.Inh;
            para.TextPosAfterBullet.Value = 0;
            para.TextPosAfterBullet.Ufe.F = BinConst.Inh;

            para.IX = styleSheet.Paras.Add(para);
            styleSheet.ID = diagram.StyleSheets.Add(styleSheet);
        }
        private static void AddNoneStyleSheet(Diagram diagram)
        {
            StyleSheet styleSheet = new StyleSheet(diagram.StyleSheets.Node);
            styleSheet.Name = "None";
            styleSheet.NameU = "None";
            styleSheet.StyleProp.EnableFillProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableLineProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableTextProps.Value = BOOL.True;

            styleSheet.Fill.FillForegnd.Value = "1";
            styleSheet.Fill.FillForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgnd.Value = "0";
            styleSheet.Fill.FillBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillPattern.Value = 0;
            styleSheet.Fill.ShdwForegnd.Value = "0";
            styleSheet.Fill.ShdwForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgnd.Value = "1";
            styleSheet.Fill.ShdwBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwPattern.Value = 0;
            styleSheet.Fill.ShdwPattern.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillForegndTrans.Value = 0;
            styleSheet.Fill.FillForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgndTrans.Value = 0;
            styleSheet.Fill.FillBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwForegndTrans.Value = 0;
            styleSheet.Fill.ShdwForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgndTrans.Value = 1;
            styleSheet.Fill.ShdwBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.UsePage;
            styleSheet.Fill.ShapeShdwType.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetX.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetX.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetY.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetY.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwObliqueAngle.Value = 0;
            styleSheet.Fill.ShapeShdwObliqueAngle.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwScaleFactor.Value = 0;
            styleSheet.Fill.ShapeShdwScaleFactor.Ufe.F = BinConst.Inh;

            styleSheet.Line.LineWeight.Value = 0.01;
            styleSheet.Line.LineWeight.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineColor.Value = "0";
            styleSheet.Line.LineColor.Ufe.F = BinConst.Inh;
            styleSheet.Line.LinePattern.Value = 0;
            styleSheet.Line.Rounding.Value = 0;
            styleSheet.Line.Rounding.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.EndArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrow.Value = 0;
            styleSheet.Line.BeginArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrow.Value = 0;
            styleSheet.Line.EndArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineCap.Value = 0;
            styleSheet.Line.LineCap.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.BeginArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineColorTrans.Value = 0;
            styleSheet.Line.LineColorTrans.Ufe.F = BinConst.Inh;

            styleSheet.ID = diagram.StyleSheets.Add(styleSheet);
        }
        private static void AddNormalStyleSheet(Diagram diagram)
        {
            StyleSheet styleSheet = new StyleSheet(diagram.StyleSheets.Node);
            styleSheet.Name = "Normal";
            styleSheet.NameU = "Normal";
            styleSheet.StyleProp.EnableFillProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableLineProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableTextProps.Value = BOOL.True;

            styleSheet.TextBlock.LeftMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.LeftMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.RightMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.RightMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.TopMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.TopMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.BottomMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.BottomMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;
            styleSheet.TextBlock.VerticalAlign.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextBkgnd.Value = "0";
            styleSheet.TextBlock.TextBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.DefaultTabStop.Value = 0.590551181102362;
            styleSheet.TextBlock.DefaultTabStop.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextDirection.Value = TextDirectionValue.Horizontal;
            styleSheet.TextBlock.TextDirection.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextBkgndTrans.Value = 0;
            styleSheet.TextBlock.TextBkgndTrans.Ufe.F = BinConst.Inh;

            styleSheet.ID = diagram.StyleSheets.Add(styleSheet);
        }
        private static void AddGuideStyleSheet(Diagram diagram)
        {
            StyleSheet styleSheet = new StyleSheet(diagram.StyleSheets.Node);
            styleSheet.Name = "Guide";
            styleSheet.NameU = "Guide";
            styleSheet.StyleProp.EnableFillProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableLineProps.Value = BOOL.True;
            styleSheet.StyleProp.EnableTextProps.Value = BOOL.True;

            styleSheet.Line.LineWeight.Value = 0;
            styleSheet.Line.LineWeight.Ufe.Unit = MeasureConst.PT;
            styleSheet.Line.LineColor.Value = "#7f7f7f";
            styleSheet.Line.LinePattern.Value = LinePatternValue.ShortDashDoubleDot;
            styleSheet.Line.Rounding.Value = 0;
            styleSheet.Line.Rounding.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.EndArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrow.Value = 0;
            styleSheet.Line.BeginArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.EndArrow.Value = 0;
            styleSheet.Line.EndArrow.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineCap.Value = 0;
            styleSheet.Line.LineCap.Ufe.F = BinConst.Inh;
            styleSheet.Line.BeginArrowSize.Value = ArrowSizeValue.Medium;
            styleSheet.Line.BeginArrowSize.Ufe.F = BinConst.Inh;
            styleSheet.Line.LineColorTrans.Value = 0;
            styleSheet.Line.LineColorTrans.Ufe.F = BinConst.Inh;

            styleSheet.Fill.FillForegnd.Value = "1";
            styleSheet.Fill.FillForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgnd.Value = "0";
            styleSheet.Fill.FillBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillPattern.Value = 0;
            styleSheet.Fill.ShdwForegnd.Value = "0";
            styleSheet.Fill.ShdwForegnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgnd.Value = "1";
            styleSheet.Fill.ShdwBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwPattern.Value = 0;
            styleSheet.Fill.ShdwPattern.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillForegndTrans.Value = 0;
            styleSheet.Fill.FillForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.FillBkgndTrans.Value = 0;
            styleSheet.Fill.FillBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwForegndTrans.Value = 0;
            styleSheet.Fill.ShdwForegndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShdwBkgndTrans.Value = 1;
            styleSheet.Fill.ShdwBkgndTrans.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.UsePage;
            styleSheet.Fill.ShapeShdwType.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetX.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetX.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwOffsetY.Value = 0;
            styleSheet.Fill.ShapeShdwOffsetY.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwObliqueAngle.Value = 0;
            styleSheet.Fill.ShapeShdwObliqueAngle.Ufe.F = BinConst.Inh;
            styleSheet.Fill.ShapeShdwScaleFactor.Value = 0;
            styleSheet.Fill.ShapeShdwScaleFactor.Ufe.F = BinConst.Inh;

            styleSheet.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;
            styleSheet.Layout.ConFixedCode.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ConLineJumpCode.Value = ConLineJumpCodeValue.PageDefault;
            styleSheet.Layout.ConLineJumpCode.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ConLineJumpDirX.Value = ConLineJumpDirXValue.PageDefault;
            styleSheet.Layout.ConLineJumpDirX.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ConLineJumpDirY.Value = ConLineJumpDirYValue.PageDefault;
            styleSheet.Layout.ConLineJumpDirY.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ConLineJumpStyle.Value = ConLineJumpStyleValue.PageDefault;
            styleSheet.Layout.ConLineJumpStyle.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ConLineRouteExt.Value = ConLineRouteExtValue.PageDefault;
            styleSheet.Layout.ConLineRouteExt.Ufe.F = BinConst.Inh;
            styleSheet.Layout.DisplayLevel.Value = 0;
            styleSheet.Layout.DisplayLevel.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ShapeFixedCode.Value = 0;
            styleSheet.Layout.ShapeFixedCode.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ShapePermeablePlace.Value = BOOL.True;
            styleSheet.Layout.ShapePermeableX.Value = BOOL.True;
            styleSheet.Layout.ShapePermeableY.Value = BOOL.True;
            styleSheet.Layout.ShapePlaceFlip.Value = ShapePlaceFlipValue.UsePageDefault;
            styleSheet.Layout.ShapePlaceFlip.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ShapePlaceStyle.Value = ShapePlaceStyleValue.PlaceDefault;
            styleSheet.Layout.ShapePlaceStyle.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ShapePlowCode.Value = ShapePlowCodeValue.UsePageDefault;
            styleSheet.Layout.ShapePlowCode.Ufe.F = BinConst.Inh;
            styleSheet.Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.PageDefault;
            styleSheet.Layout.ShapeRouteStyle.Ufe.F = BinConst.Inh;

            styleSheet.Misc.BegTrigger.Value = 0;
            styleSheet.Misc.BegTrigger.Ufe.F = BinConst.NoFormula;
            styleSheet.Misc.Calendar.Value = CalendarValue.Western;
            styleSheet.Misc.Calendar.Ufe.F = BinConst.Inh;
            styleSheet.Misc.DropOnPageScale.Value = 1;
            styleSheet.Misc.DropOnPageScale.Ufe.F = BinConst.Inh;
            styleSheet.Misc.DynFeedback.Value = DynFeedbackValue.RemainStraight;
            styleSheet.Misc.DynFeedback.Ufe.F = BinConst.Inh;
            styleSheet.Misc.EndTrigger.Value = 0;
            styleSheet.Misc.EndTrigger.Ufe.F = BinConst.NoFormula;
            styleSheet.Misc.GlueType.Value = GlueTypeValue.AllowDynamicGlueForDynamicConnector;
            styleSheet.Misc.GlueType.Ufe.F = BinConst.Inh;
            styleSheet.Misc.LangID.Value = 1033;
            styleSheet.Misc.LangID.Ufe.F = BinConst.Inh;
            styleSheet.Misc.NonPrinting.Value = BOOL.True;
            styleSheet.Misc.ObjType.Value = ObjTypeValue.DrawingContext;
            styleSheet.Misc.ObjType.Ufe.F = BinConst.Inh;
            styleSheet.Misc.WalkPreference.Value = WalkPreferenceValue.SideToSideConnections;
            styleSheet.Misc.WalkPreference.Ufe.F = BinConst.Inh;

            styleSheet.TextBlock.LeftMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.LeftMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.LeftMargin.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.RightMargin.Value = 0.055555555555555552;
            styleSheet.TextBlock.RightMargin.Ufe.Unit = MeasureConst.PT;
            styleSheet.TextBlock.RightMargin.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TopMargin.Value = 0;
            styleSheet.TextBlock.BottomMargin.Value = 0;
            styleSheet.TextBlock.VerticalAlign.Value = VerticalAlignValue.Bottom;
            styleSheet.TextBlock.TextBkgnd.Value = "0";
            styleSheet.TextBlock.TextBkgnd.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.DefaultTabStop.Value = 0.5905511811023622;
            styleSheet.TextBlock.DefaultTabStop.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextDirection.Value = 0;
            styleSheet.TextBlock.TextDirection.Ufe.F = BinConst.Inh;
            styleSheet.TextBlock.TextBkgndTrans.Value = 0;
            styleSheet.TextBlock.TextBkgndTrans.Ufe.F = BinConst.Inh;

            Char currentChar = new Char();
            currentChar.AsianFont.Value = 0;
            currentChar.AsianFont.Ufe.F = BinConst.Inh;
            currentChar.Case.Value = CaseValue.NormalCase;
            currentChar.Case.Ufe.F = BinConst.Inh;
            currentChar.Font.Value = 3;
            currentChar.Font.Ufe.F = BinConst.Inh;
            currentChar.Color.Value = "#0000ff";
            currentChar.ColorTrans.Value = 0;
            currentChar.ColorTrans.Ufe.F = BinConst.Inh;
            currentChar.ComplexScriptFont.Value = 0;
            currentChar.ComplexScriptFont.Ufe.F = BinConst.Inh;
            currentChar.ComplexScriptSize.Value = -1;
            currentChar.ComplexScriptSize.Ufe.F = BinConst.Inh;
            currentChar.Letterspace.Value = 0;
            currentChar.Letterspace.Ufe.F = BinConst.Inh;
            currentChar.Style.Value = 0;
            currentChar.Style.Ufe.F = BinConst.Inh;
            currentChar.FontScale.Value = 1;
            currentChar.FontScale.Ufe.F = BinConst.Inh;
            currentChar.Size.Value = 0.125;
            currentChar.LangID.Value = 1033;
            currentChar.LangID.Ufe.F = BinConst.Inh;

            currentChar.IX = styleSheet.Chars.Add(currentChar);

            styleSheet.ID = diagram.StyleSheets.Add(styleSheet);
        }

        private static void SetFillLineTextStyleSheet(Diagram diagram)
        {
            diagram.StyleSheets[1].FillStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[1].TextStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[1].LineStyle = diagram.StyleSheets[3];

            diagram.StyleSheets[2].FillStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[2].LineStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[2].TextStyle = diagram.StyleSheets[3];

            diagram.StyleSheets[3].FillStyle = diagram.StyleSheets[0];
            diagram.StyleSheets[3].LineStyle = diagram.StyleSheets[0];
            diagram.StyleSheets[3].TextStyle = diagram.StyleSheets[0];

            diagram.StyleSheets[4].FillStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[4].LineStyle = diagram.StyleSheets[3];
            diagram.StyleSheets[4].TextStyle = diagram.StyleSheets[3];
        }

        public static void SetColors(ColorEntryCollection colors)
        {
            string[] stringColors = new string[]
                {"#000000",
                "#FFFFFF",
                "#FF0000",
                "#00FF00",
                "#0000FF",
                "#FFFF00",
                "#FF00FF",
                "#00FFFF",
                "#800000",
                "#008000",
                "#000080",
                "#808000",
                "#800080",
                "#008080",
                "#C0C0C0",
                "#E6E6E6",
                "#CDCDCD",
                "#B3B3B3",
                "#9A9A9A",
                "#808080",
                "#666666",
                "#4D4D4D",
                "#333333",
                "#1A1A1A",
                "#7F7F7F",
                };
            foreach (string itemStringColor in stringColors)
            {
                ColorEntry color = new ColorEntry(colors.Node);
                color.Color = MiscUtils.ColorFromString(itemStringColor);
                color.IX = colors.Add(color);
            }
        }

        public static void SetFonts(Diagram diagram)
        {
            string[] fontNames = new string[]
                {"Arial Unicode MS",
                "Symbol",
                "Wingdings",
                "Arial",
                "SimSun",
                "PMingLiU",
                "MS PGothic",
                "Dotum",
                "Sylfaen",
                "Estrangelo Edessa",
                "Vrinda",
                "Shruti",
                "Mangal",
                "Tunga",
                "Sendnya",
                "Raavi",
                "Dhenu",
                "Latha",
                "Gautami",
                "Cordia New",
                "MS Farsi",
                "Gulim",
                "Times New Roman",
                };
            foreach (string fontName in fontNames)
            {
                Font font = new Font(diagram.Fonts.Node);
                font.Name = fontName;
                font.ID = diagram.Fonts.Add(font);
            }
        }

        public static void CreateOnePage(Diagram diagram)
        {
            Page page = new Page(diagram.Pages.Node);
            page.ID = diagram.Pages.Add(page);

            page.NameU = "Page" + "-" + page.ID;
            page.Name = page.NameU;
            page.PageSheet.PageProps.PageWidth.Value = 8.26771653543307;
            page.PageSheet.PageProps.PageHeight.Value = 11.69291338582677;
            page.PageSheet.PrintProps.PaperKind.Value = 9;
            page.PageSheet.PrintProps.PaperSource.Value = 7;
            page.PageSheet.PrintProps.PrintGrid.Value = BOOL.False;
            page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
        }

        public static void FillPageDefaultValue(Page page)
        {
            page.PageSheet.PageProps.PageWidth.Value = 8.26771653543307;
            page.PageSheet.PageProps.PageHeight.Value = 11.69291338582677;
            page.PageSheet.PageProps.DrawingScale.Value = 0.03937007874015748;
            page.PageSheet.PageProps.PageScale.Value = 0.03937007874015748;

            
        }
        
    }
}
