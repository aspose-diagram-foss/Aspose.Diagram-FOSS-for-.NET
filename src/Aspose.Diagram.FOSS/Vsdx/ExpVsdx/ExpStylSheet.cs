using System;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.OpenXML
{
    /// <summary>
    /// Write StyleSheet for vsdx
    /// </summary>
    internal class ExpStyleSheet
    {
        private StyleSheet m_styleSheet;
        private XmlTextWriter m_writer;
        internal ExpStyleSheet(StyleSheet styleSheet, XmlTextWriter writer)
        {
            m_styleSheet = styleSheet;
            m_writer = writer;

        }
        internal void Write()
        {
            m_writer.WriteStartElement(StyleSheetConst.StyleSheet);
            SaveAttributes();

            //write style prop
            WriteStyleProp();

            //write line
            WriteLine();
            WriteGradientLine();
            //write fill
            WriteFill();
            WriteGradientFill();
            //write event
            WriteEvent();


            //write TextBlock
            WriteTextBlock();   

            //write protection
            WriteProtection();

            //write misc
            WriteMisc();

            //write RulerGrid
            WriteRulerGrid();

            //write PrintProps
            WritePrintProps();

            //write Image
            WriteImage();

            //write Group
            WriteGroup();

            //write Layout
            WriteLayout();

            //write PageLayout
            WritePageLayout();

            //write ThemeProps
            WriteThemeProps();

            //write Chars
            WriteChars();

            //write Paras
            WriteParas();

            //write Tabs
            WriteTabs();

            //write Connections
            WriteConnections();

            //write Connections
            WriteConnectionABCDs();

            //write ForeignData
            WriteForeignData();
            m_writer.WriteEndElement();

        }
        private void WriteForeignData()
        {
            ExpForeignData expData = new ExpForeignData(m_styleSheet.ForeignData, m_writer);
            expData.Write();
        }

        private void WritePrintProps()
        {
            ExpPrintProps expPrintProps = new ExpPrintProps(m_styleSheet.PrintProps, m_writer);
            expPrintProps.Write();
        }

        private void WriteConnectionABCDs()
        {
            if (m_styleSheet.ConnectionABCDs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionABCDConst.ConnectionABCD);
            m_writer.WriteEndElement();
            foreach (ConnectionABCD con in m_styleSheet.ConnectionABCDs)
            {
                WriteConnectionABCD(con);
            }

        }
        private void WriteConnectionABCD(ConnectionABCD con)
        {
            ExpConnectionABCD expCon = new ExpConnectionABCD(con, m_writer);
            expCon.Write();
        }

        private void WriteConnections()
        {
            if (m_styleSheet.Connections.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionConst.Connection);
            m_writer.WriteEndElement();
            foreach (Connection con in m_styleSheet.Connections)
            {
                WriteConnection(con);
            }

        }
        private void WriteConnection(Connection con)
        {
            ExpConnection expCon = new ExpConnection(con, m_writer);
            expCon.Write();
        }

        private void WriteTabs()
        {
            if (m_styleSheet.TabsCollection.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.TabsConst.Tabs);

            for (int i = 0; i < m_styleSheet.TabsCollection.Count; i++)
            {
                TabCollection tabs = m_styleSheet.TabsCollection[i];
                if (tabs.Count == 0)
                {
                    m_writer.WriteStartElement(VsdxConst.Row);
                    m_writer.WriteAttribute(DGConst.IX, 0);
                    m_writer.WriteEndElement();
                }
                else
                {
                    for (int j = 0; j < tabs.Count; j++)
                    {
                        Tab tab = tabs[j];
                        WriteTab(tab, j);
                    }
                }
            }
            m_writer.WriteEndElement();
        }

        private void WriteTab(Tab tab,int num)
        {
            ExpTab expTab= new ExpTab(tab, m_writer);
            expTab.Write(num);
        }


        private void WriteParas()
        {
            if (m_styleSheet.Paras.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ParaConst.ParaVsdx);

            foreach (Para pr in m_styleSheet.Paras)
            {
                WritePara(pr);
            }
            m_writer.WriteEndElement();
        }

        private void WritePara(Para pr)
        {
            ExpPara expPara = new ExpPara(pr, m_writer);
            expPara.Write();
        }

        private void WriteChars()
        {
            if (m_styleSheet.Chars.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.CharConst.CharVsdx);

            foreach (Char ch in m_styleSheet.Chars)
            {
                if (!ch.Font.Ufe.IsDefault)
                {
                    String f = ch.Font.Ufe.F;
                    if (MiscUtils.IsNumber(f))
                    {
                        ch.Font.Ufe.F = "";
                    }

                }
                WriteChar(ch);
            }
            m_writer.WriteEndElement();
        }

        private void WriteChar(Char ch)
        {
            ExpChar expChar = new ExpChar(ch, m_writer);
            expChar.Write();
        }
        
        private void WritePageLayout()
        {
            WriteResizePage();
            WriteEnableGrid();
            WriteDynamicsOff();
            WriteCtrlAsInput();
            WritePlaceStyle();
            WriteRouteStyle();
            WritePlaceDepth();
            WritePlowCode();
            WriteLineJumpCode();
            WriteLineJumpStyle();
            WritePageLineJumpDirX();
            WritePageLineJumpDirY();
            WriteLineToNodeX();
            WriteLineToNodeY();
            WriteBlockSizeX();
            WriteBlockSizeY();
            WriteAvenueSizeX();
            WriteAvenueSizeY();
            WriteLineToLineX();
            WriteLineToLineY();
            WriteLineJumpFactorX();
            WriteLineJumpFactorY();
            WritLineAdjustFrom();
            WritePageLineAdjustTo();
            WritePlaceFlip();
            WriteLineRouteExt();
            WritePageShapeSplit();
        }
        private void WriteThemeProps()
        {
            ExpThemeProps expCon = new ExpThemeProps(m_styleSheet.ThemeProps, m_writer);
            expCon.Write();
        }
        private void WriteLayout()
        {
            WriteShapePermeableX();
            WriteShapePermeableY();
            WriteShapePermeablePlace();
            WriteShapeFixedCode();
            WriteShapePlowCode();
            WriteShapeRouteStyle();
            WriteConFixedCode();
            WriteConLineJumpCode();
            WriteConLineJumpStyle();
            WriteConLineJumpDirX();
            WriteConLineJumpDirY();
            WriteShapePlaceFlip();
            WriteConLineRouteExt();
            WriteShapeSplit();
            WriteShapeSplittable();
        }

        private void WriteGroup()
        {
            WriteSelectMode();
            WriteDisplayMode();
            WriteIsDropTarget();
            WriteIsSnapTarget();
            WriteIsTextEditTarget();
            WriteDontMoveChildren();
        }

        private void WriteImage()
        {
            WriteGamma();
            WriteContrast();
            WriteBrightness();
            WriteSharpen();
            WriteBlur();
            WriteDenoise();
            WriteTransparency();
        }

        private void WriteRulerGrid()
        {
            WriteXRulerDensity();
            WriteYRulerDensity();
            WriteXRulerOrigin();
            WriteYRulerOrigin();
            WriteXGridDensity();
            WriteYGridDensity();
            WriteXGridSpacing();
            WriteYGridSpacing();
            WriteXGridOrigin();
            WriteYGridOrigin();
        }
        private void WriteMisc()
        {
            WriteNoObjHandles();
            WriteNonPrinting();
            WriteNoCtlHandles();
            WriteNoAlignBox();
            WriteUpdateAlignBox();
            WriteHideText();
            WriteDynFeedback();
            WriteGlueType();
            WriteWalkPreference();
            WriteBegTrigger();
            WriteEndTrigger();
            WritObjType();
            WriteComment();
            WriteIsDropSource();
            WriteNoLiveDynamics();
            WriteLangID();
            WriteShapeKeywords();
            WriteDropOnPageScale();
            WriteLocalizeMerge();
            WriteCalendar();
        }
        private void WriteProtection()
        {
            WriteLockWidth();
            WriteLockHeight();
            WriteLockMoveX();
            WriteLockMoveY();
            WriteLockAspect();
            WriteLockDelete();
            WriteLockBegin();
            WriteLockEnd();
            WriteLockRotate();
            WriteLockCrop();
            WriteLockVtxEdit();
            WriteLockTextEdit();
            WriteLockFormat();
            WriteLockGroup();
            WriteLockCalcWH();
            WriteLockSelect();
            WriteLockCustProp();
            WriteLockFromGroupFormat();
            WriteLockThemeColors();
            WriteLockThemeEffects();
        }
        private void WriteStyleProp()
        {
            WriteEnableLineProps();
            WriteEnableFillProps();
            WriteEnableTextProps();
            WriteHideForApply();

        }
        private void WriteLine()
        {
            new ExpLine(m_styleSheet.Line, m_writer).Write();
        }
        private void WriteGradientLine()
        {
            new ExpLineGradient(m_styleSheet.Line.GradientLine, m_writer).Write();
        }
        private void WriteFill()
        {
            new ExpFill(m_styleSheet.Fill, m_writer).Write();
        }
        private void WriteGradientFill()
        {
            new ExpGradientFill(m_styleSheet.Fill.GradientFill, m_writer).Write();
        }
        private void WriteEvent()
        {

            new ExpEvent(m_styleSheet.Event, m_writer).Write();
        }

        private void WriteTextBlock()
        {
            WriteLeftMargin();
            WriteRightMargin();
            WriteTopMargin();
            WriteBottomMargin();
            WriteVerticalAlign();
            WriteTextBkgnd();
            WriteDefaultTabStop();
            WriteTextDirection();
            WriteTextBkgndTrans();

        }
        private void SaveAttributes()
        {
            m_writer.WriteAttribute(StyleSheetConst.ID, m_styleSheet.ID);
            m_writer.WriteAttributeString(StyleSheetConst.Name, m_styleSheet.Name);
            m_writer.WriteAttributeString(StyleSheetConst.NameU, m_styleSheet.NameU);
            if (m_styleSheet.LineStyle != null)
            {
                m_writer.WriteAttribute(StyleSheetConst.LineStyle, m_styleSheet.LineStyle.ID);
            }
            if (m_styleSheet.FillStyle != null)
            {
                m_writer.WriteAttribute(StyleSheetConst.FillStyle, m_styleSheet.FillStyle.ID);
            }
            if (m_styleSheet.TextStyle != null)
            {
                m_writer.WriteAttribute(StyleSheetConst.TextStyle, m_styleSheet.TextStyle.ID);
            }
        }

        #region WriteStyleProp
        internal void WriteEnableLineProps()
        {
            m_writer.SaveValue(DGConst.StylePropConst.EnableLineProps,m_styleSheet.StyleProp.EnableLineProps);
        }

        internal void WriteEnableFillProps()
        {
            m_writer.SaveValue(DGConst.StylePropConst.EnableFillProps, m_styleSheet.StyleProp.EnableFillProps);
        }

        internal void WriteEnableTextProps()
        {
            m_writer.SaveValue(DGConst.StylePropConst.EnableTextProps, m_styleSheet.StyleProp.EnableTextProps);

        }

        internal void WriteHideForApply()
        {
            m_writer.SaveValue(DGConst.StylePropConst.HideForApply, m_styleSheet.StyleProp.HideForApply);       
        }
        #endregion
 


        #region Write text block
        //write text block
        internal void WriteLeftMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.LeftMargin, m_styleSheet.TextBlock.LeftMargin);
        }
        internal void WriteRightMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.RightMargin, m_styleSheet.TextBlock.RightMargin);
        }
        internal void WriteTopMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TopMargin, m_styleSheet.TextBlock.TopMargin);
        }
        internal void WriteBottomMargin()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.BottomMargin, m_styleSheet.TextBlock.BottomMargin);
        }
        internal void WriteVerticalAlign()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.VerticalAlign,m_styleSheet.TextBlock.VerticalAlign.Ufe, (int)m_styleSheet.TextBlock.VerticalAlign.Value);
        }

        internal void WriteTextBkgnd()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextBkgnd, m_styleSheet.TextBlock.TextBkgnd);
        }

        internal void WriteDefaultTabStop()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.DefaultTabStop, m_styleSheet.TextBlock.DefaultTabStop);
        }

        internal void WriteTextDirection()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextDirection, m_styleSheet.TextBlock.TextDirection.Ufe, (int)m_styleSheet.TextBlock.TextDirection.Value);

        }

        internal void WriteTextBkgndTrans()
        {
            m_writer.SaveValue(DGConst.TextBlockConst.TextBkgndTrans, m_styleSheet.TextBlock.TextBkgndTrans);
  
        }
        #endregion

        #region Write Protection
        //write Protection
        internal void WriteLockWidth()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockWidth, m_styleSheet.Protection.LockWidth);
  
        }

        internal void WriteLockHeight()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockHeight, m_styleSheet.Protection.LockHeight);
        }

        internal void WriteLockMoveX()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockMoveX, m_styleSheet.Protection.LockMoveX);
        }
        internal void WriteLockMoveY()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockMoveY, m_styleSheet.Protection.LockMoveY);
        }
        internal void WriteLockAspect()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockAspect, m_styleSheet.Protection.LockAspect);
        }
        internal void WriteLockDelete()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockDelete, m_styleSheet.Protection.LockDelete);
        }
        internal void WriteLockBegin()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockBegin, m_styleSheet.Protection.LockBegin);
        }
        internal void WriteLockEnd()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockEnd, m_styleSheet.Protection.LockEnd);
        }
        internal void WriteLockRotate()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockRotate, m_styleSheet.Protection.LockRotate);
        }
        internal void WriteLockCrop()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCrop, m_styleSheet.Protection.LockCrop);
        }
        internal void WriteLockVtxEdit()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockVtxEdit, m_styleSheet.Protection.LockVtxEdit);
        }
        internal void WriteLockTextEdit()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockTextEdit, m_styleSheet.Protection.LockTextEdit);
        }
        internal void WriteLockFormat()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockFormat, m_styleSheet.Protection.LockFormat);
        }
        internal void WriteLockGroup()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockGroup, m_styleSheet.Protection.LockGroup);
        }
        internal void WriteLockCalcWH()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCalcWH, m_styleSheet.Protection.LockCalcWH);
        }
        internal void WriteLockSelect()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockSelect, m_styleSheet.Protection.LockSelect);
        }
        internal void WriteLockCustProp()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockCustProp, m_styleSheet.Protection.LockCustProp);
        }
        internal void WriteLockFromGroupFormat()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockFromGroupFormat, m_styleSheet.Protection.LockFromGroupFormat);
        }
        internal void WriteLockThemeColors()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockThemeColors, m_styleSheet.Protection.LockThemeColors);
        }
        internal void WriteLockThemeEffects()
        {
            m_writer.SaveValue(DGConst.ProtectionConst.LockThemeEffects, m_styleSheet.Protection.LockThemeEffects);
        }
        //none
        internal void WriteLockThemeConnectors()
        {
            
        }

        #endregion

        #region Write Misc
        //write Misc
        internal void WriteNoObjHandles()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoObjHandles, m_styleSheet.Misc.NoObjHandles);

        }
        internal void WriteNonPrinting()
        {
            m_writer.SaveValue(DGConst.MiscConst.NonPrinting, m_styleSheet.Misc.NonPrinting);

        }
        internal void WriteNoCtlHandles()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoCtlHandles, m_styleSheet.Misc.NoCtlHandles);

        }
        internal void WriteNoAlignBox()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoAlignBox, m_styleSheet.Misc.NoAlignBox);

        }
        internal void WriteUpdateAlignBox()
        {
            m_writer.SaveValue(DGConst.MiscConst.UpdateAlignBox, m_styleSheet.Misc.UpdateAlignBox);

        }
        internal void WriteHideText()
        {
            m_writer.SaveValue(DGConst.MiscConst.HideText, m_styleSheet.Misc.HideText);

        }
        internal void WriteDynFeedback()
        {
            m_writer.SaveValue(DGConst.MiscConst.DynFeedback, m_styleSheet.Misc.DynFeedback.Ufe, (int)m_styleSheet.Misc.DynFeedback.Value);

        }
        internal void WriteGlueType()
        {
            m_writer.SaveValue(DGConst.MiscConst.GlueType, m_styleSheet.Misc.GlueType.Ufe, (int)m_styleSheet.Misc.GlueType.Value);

        }
        internal void WriteWalkPreference()
        {
            m_writer.SaveValue(DGConst.MiscConst.WalkPreference, m_styleSheet.Misc.WalkPreference.Ufe, (int)m_styleSheet.Misc.WalkPreference.Value);

        }
        internal void WriteBegTrigger()
        {
            m_writer.SaveValue(DGConst.MiscConst.BegTrigger, m_styleSheet.Misc.BegTrigger);
        }
        internal void WriteEndTrigger()
        {
            m_writer.SaveValue(DGConst.MiscConst.EndTrigger, m_styleSheet.Misc.EndTrigger);
        }
        internal void WritObjType()
        {
            m_writer.SaveValue(DGConst.MiscConst.ObjType, m_styleSheet.Misc.ObjType.Ufe, (int)m_styleSheet.Misc.ObjType.Value);
        }
        internal void WriteComment()
        {
            m_writer.SaveValue(DGConst.MiscConst.Comment, m_styleSheet.Misc.Comment);
        }
        internal void WriteIsDropSource()
        {
            m_writer.SaveValue(DGConst.MiscConst.IsDropSource, m_styleSheet.Misc.IsDropSource);
        }
        internal void WriteNoLiveDynamics()
        {
            m_writer.SaveValue(DGConst.MiscConst.NoLiveDynamics, m_styleSheet.Misc.NoLiveDynamics);
        }
        internal void WriteLangID()
        {
            m_writer.SaveValue(DGConst.MiscConst.LangID, m_styleSheet.Misc.LangID);
        }
        internal void WriteShapeKeywords()
        {
            m_writer.SaveValue(DGConst.MiscConst.ShapeKeywords, m_styleSheet.Misc.ShapeKeywords);
        }
        internal void WriteDropOnPageScale()
        {
            m_writer.SaveValue(DGConst.MiscConst.DropOnPageScale, m_styleSheet.Misc.DropOnPageScale);
        }
        internal void WriteLocalizeMerge()
        {
            m_writer.SaveValue(DGConst.MiscConst.LocalizeMerge, m_styleSheet.Misc.LocalizeMerge);
        }
        internal void WriteCalendar()
        {
            m_writer.SaveValue(DGConst.MiscConst.Calendar, m_styleSheet.Misc.Calendar.Ufe, (int)m_styleSheet.Misc.Calendar.Value);
        }
        #endregion

        #region WriteRulerGrid
        internal void WriteXRulerDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XRulerDensity, m_styleSheet.RulerGrid.XRulerDensity.Ufe,(int)m_styleSheet.RulerGrid.XRulerDensity.Value);
        }

        internal void WriteYRulerDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YRulerDensity, m_styleSheet.RulerGrid.YRulerDensity.Ufe, (int)m_styleSheet.RulerGrid.YRulerDensity.Value);
        }


        internal void WriteXRulerOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XRulerOrigin, m_styleSheet.RulerGrid.XRulerOrigin);
        }

        internal void WriteYRulerOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YRulerOrigin, m_styleSheet.RulerGrid.YRulerOrigin);
        }

        internal void WriteXGridDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridDensity, m_styleSheet.RulerGrid.XGridDensity.Ufe, (int)m_styleSheet.RulerGrid.XGridDensity.Value);
        }
        internal void WriteYGridDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridDensity, m_styleSheet.RulerGrid.YGridDensity.Ufe, (int)m_styleSheet.RulerGrid.YGridDensity.Value);
        }

        internal void WriteXGridSpacing()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridSpacing, m_styleSheet.RulerGrid.XGridSpacing);
        }
        internal void WriteYGridSpacing()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridSpacing, m_styleSheet.RulerGrid.YGridSpacing);
        }
        internal void WriteXGridOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridOrigin, m_styleSheet.RulerGrid.XGridOrigin);
        }
        internal void WriteYGridOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridOrigin, m_styleSheet.RulerGrid.YGridOrigin);
        }


        #endregion

        #region WriteImage
        internal void WriteGamma()
        {
            m_writer.SaveValue(DGConst.ImageConst.Gamma, m_styleSheet.Image.Gamma);
        }

        internal void WriteContrast()
        {
            m_writer.SaveValue(DGConst.ImageConst.Contrast, m_styleSheet.Image.Contrast);
        }

        internal void WriteBrightness()
        {
            m_writer.SaveValue(DGConst.ImageConst.Brightness, m_styleSheet.Image.Brightness);
        }

        internal void WriteSharpen()
        {
            m_writer.SaveValue(DGConst.ImageConst.Sharpen, m_styleSheet.Image.Sharpen);
        }

        internal void WriteBlur()
        {
            m_writer.SaveValue(DGConst.ImageConst.Blur, m_styleSheet.Image.Blur);
        }
        internal void WriteDenoise()
        {
            m_writer.SaveValue(DGConst.ImageConst.Denoise, m_styleSheet.Image.Denoise);
        }
        internal void WriteTransparency()
        {
            m_writer.SaveValue(DGConst.ImageConst.Transparency, m_styleSheet.Image.Transparency);
        } 

        #endregion

        #region WriteGroup
        internal void WriteSelectMode()
        {
            m_writer.SaveValue(DGConst.GroupConst.SelectMode, m_styleSheet.Group.SelectMode.Ufe,(int)m_styleSheet.Group.SelectMode.Value);
        }
        internal void WriteDisplayMode()
        {
            m_writer.SaveValue(DGConst.GroupConst.DisplayMode, m_styleSheet.Group.DisplayMode.Ufe, (int)m_styleSheet.Group.DisplayMode.Value);
        }
        internal void WriteIsDropTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsDropTarget, m_styleSheet.Group.IsDropTarget);
        }
        internal void WriteIsSnapTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsSnapTarget, m_styleSheet.Group.IsSnapTarget);
        }
        internal void WriteIsTextEditTarget()
        {
            m_writer.SaveValue(DGConst.GroupConst.IsTextEditTarget, m_styleSheet.Group.IsTextEditTarget);
        }
        internal void WriteDontMoveChildren()
        {
            m_writer.SaveValue(DGConst.GroupConst.DontMoveChildren, m_styleSheet.Group.DontMoveChildren);
        } 

        #endregion

        #region WriteLayout
        internal void WriteShapePermeableX()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeableX, m_styleSheet.Layout.ShapePermeableX);
        }

        internal void WriteShapePermeableY()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeableY, m_styleSheet.Layout.ShapePermeableY);
        }

        internal void WriteShapePermeablePlace()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePermeablePlace, m_styleSheet.Layout.ShapePermeablePlace);
        }

        internal void WriteShapeFixedCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeFixedCode, m_styleSheet.Layout.ShapeFixedCode.Ufe, (int)m_styleSheet.Layout.ShapeFixedCode.Value);
        }

        internal void WriteShapePlowCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePlowCode, m_styleSheet.Layout.ShapePlowCode.Ufe, (int)m_styleSheet.Layout.ShapePlowCode.Value);
        }
        internal void WriteShapeRouteStyle()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeRouteStyle, m_styleSheet.Layout.ShapeRouteStyle.Ufe, (int)m_styleSheet.Layout.ShapeRouteStyle.Value);
        }
        internal void WriteConFixedCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConFixedCode, m_styleSheet.Layout.ConFixedCode.Ufe, (int)m_styleSheet.Layout.ConFixedCode.Value);
        }
        internal void WriteConLineJumpCode()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpCode, m_styleSheet.Layout.ConLineJumpCode.Ufe, (int)m_styleSheet.Layout.ConLineJumpCode.Value);
        }
        internal void WriteConLineJumpStyle()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpStyle, m_styleSheet.Layout.ConLineJumpStyle.Ufe, (int)m_styleSheet.Layout.ConLineJumpStyle.Value);
        }

        internal void WriteConLineJumpDirX()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpDirX, m_styleSheet.Layout.ConLineJumpDirX.Ufe, (int)m_styleSheet.Layout.ConLineJumpDirX.Value);
        }
        internal void WriteConLineJumpDirY()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineJumpDirY, m_styleSheet.Layout.ConLineJumpDirY.Ufe, (int)m_styleSheet.Layout.ConLineJumpDirY.Value);
        }

        internal void WriteShapePlaceFlip()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapePlaceFlip, m_styleSheet.Layout.ShapePlaceFlip.Ufe, (int)m_styleSheet.Layout.ShapePlaceFlip.Value);
        }
        internal void WriteConLineRouteExt()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ConLineRouteExt, m_styleSheet.Layout.ConLineRouteExt.Ufe, (int)m_styleSheet.Layout.ConLineRouteExt.Value);
        }

        internal void WriteShapeSplit()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeSplit, m_styleSheet.Layout.ShapeSplit);
        }

        internal void WriteShapeSplittable()
        {
            m_writer.SaveValue(DGConst.LayoutConst.ShapeSplittable, m_styleSheet.Layout.ShapeSplittable);
        }



        #endregion

        #region WritePageLayout
        internal void WriteResizePage()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.ResizePage, m_styleSheet.PageLayout.ResizePage);
        }
        internal void WriteEnableGrid()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.EnableGrid, m_styleSheet.PageLayout.EnableGrid);
        }

        internal void WriteDynamicsOff()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.DynamicsOff, m_styleSheet.PageLayout.DynamicsOff);
        }

        internal void WriteCtrlAsInput()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.CtrlAsInput, m_styleSheet.PageLayout.CtrlAsInput);
        }

        internal void WritePlaceStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceStyle, m_styleSheet.PageLayout.PlaceStyle.Ufe, (int)m_styleSheet.PageLayout.PlaceStyle.Value);
        }

        internal void WriteRouteStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.RouteStyle, m_styleSheet.PageLayout.RouteStyle.Ufe, (int)m_styleSheet.PageLayout.RouteStyle.Value);
        }

        internal void WritePlaceDepth()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceDepth, m_styleSheet.PageLayout.PlaceDepth.Ufe, (int)m_styleSheet.PageLayout.PlaceDepth.Value);
        }
        internal void WritePlowCode()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlowCode, m_styleSheet.PageLayout.PlowCode);
        }
        internal void WriteLineJumpCode()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpCode, m_styleSheet.PageLayout.LineJumpCode.Ufe, (int)m_styleSheet.PageLayout.LineJumpCode.Value);
        }

        internal void WriteLineJumpStyle()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpStyle, m_styleSheet.PageLayout.LineJumpStyle.Ufe, (int)m_styleSheet.PageLayout.LineJumpStyle.Value);
        }

        internal void WritePageLineJumpDirX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageLineJumpDirX, m_styleSheet.PageLayout.PageLineJumpDirX.Ufe, (int)m_styleSheet.PageLayout.PageLineJumpDirX.Value);
        }
        internal void WritePageLineJumpDirY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageLineJumpDirY, m_styleSheet.PageLayout.PageLineJumpDirY.Ufe, (int)m_styleSheet.PageLayout.PageLineJumpDirY.Value);
        }
        internal void WriteLineToNodeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToNodeX, m_styleSheet.PageLayout.LineToNodeX);
        }
        internal void WriteLineToNodeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToNodeY, m_styleSheet.PageLayout.LineToNodeY);
        }
        internal void WriteBlockSizeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.BlockSizeX, m_styleSheet.PageLayout.BlockSizeX);
        }
        internal void WriteBlockSizeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.BlockSizeY, m_styleSheet.PageLayout.BlockSizeY);
        }
        internal void WriteAvenueSizeX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.AvenueSizeX, m_styleSheet.PageLayout.AvenueSizeX);
        }
        internal void WriteAvenueSizeY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.AvenueSizeY, m_styleSheet.PageLayout.AvenueSizeY);
        }
        internal void WriteLineToLineX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToLineX, m_styleSheet.PageLayout.LineToLineX);
        }
        internal void WriteLineToLineY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineToLineY, m_styleSheet.PageLayout.LineToLineY);
        }
        internal void WriteLineJumpFactorX()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpFactorX, m_styleSheet.PageLayout.LineJumpFactorX);
        }
        internal void WriteLineJumpFactorY()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineJumpFactorY, m_styleSheet.PageLayout.LineJumpFactorY);
        }

        internal void WritLineAdjustFrom()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineAdjustFrom, m_styleSheet.PageLayout.LineAdjustFrom.Ufe, (int)m_styleSheet.PageLayout.LineAdjustFrom.Value);
        }
        internal void WritePageLineAdjustTo()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineAdjustTo, m_styleSheet.PageLayout.LineAdjustTo.Ufe, (int)m_styleSheet.PageLayout.LineAdjustTo.Value);
        }
        internal void WritePlaceFlip()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PlaceFlip, m_styleSheet.PageLayout.PlaceFlip.Ufe, (int)m_styleSheet.PageLayout.PlaceFlip.Value);
        }
        internal void WriteLineRouteExt()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.LineRouteExt, m_styleSheet.PageLayout.LineRouteExt.Ufe, (int)m_styleSheet.PageLayout.LineRouteExt.Value);
        }

        internal void WritePageShapeSplit()
        {
            m_writer.SaveValue(DGConst.PageLayoutConst.PageShapeSplit, m_styleSheet.PageLayout.PageShapeSplit);
        }
        #endregion

        
    }
}
