using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.Manipulation;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;


namespace Aspose.Diagram.OpenXML
{
    class ExpShape
    {
        private Shape m_shape;
        private XmlTextWriter m_writer;
        internal ExpShape(Shape shape, XmlTextWriter writer)
        {
            m_shape = shape;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(ShapeConst.Shape);
            SaveAttributes();
            WriteXForm();
            WriteAct();
            WriteEvent();
            WriteLine();
            WriteGradientLine();
            WriteFill();
            WriteGradientFill();
            WriteXForm1D();
            WriteTextBlock();
            WriteTextXForm();
            WriteUser();
            WriteLayerMem();
            WriteAlign();
            WriteProtection();
            WriteHelp();
            WriteMisc();
            WriteImage();
            WriteGroup();
            WriteLayout();
            WriteForeign();
            WriteControl();
            WriteProp();
            WriteScratchs();
            WriteField();
            WriteTab();
            WriteHyperlink();
            WriteThemeProps();
            WriteConnections();
            WriteConnectionABCDs();
            WritePara();
            WriteChar();
            WriteGeom();
            WriteText();
            WriteData1();
            WriteData2();
            WriteData3();
            WriteForeignData();
            WriteSmartTagDefs();
            WriteShapes();


            m_writer.WriteEndElement();


        }

        public void WriteShapes()
        {
            if (m_shape.Shapes!=null && !m_shape.Shapes.IsDefault)
            {
                m_writer.WriteStartElement(ShapeConst.Shapes);
                SaveShape();
                m_writer.WriteEndElement();
            }
        }

        public void SaveShape()
        {
            foreach (Shape shape in m_shape.Shapes)
            {
                new ExpShape(shape, m_writer).Write();
            }
        }
        public void WriteScratchs()
        {
            if (m_shape.Scratchs==null || m_shape.Scratchs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ScratchConst.Scratch);
            foreach (Scratch scratch in m_shape.Scratchs)
            {
                ExpScratch expDoc = new ExpScratch(scratch, m_writer);
                expDoc.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteSmartTagDefs()
        {
            if (m_shape.SmartTagDefs == null || m_shape.SmartTagDefs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ActionTag);
            foreach (SmartTagDef def in m_shape.SmartTagDefs)
            {
                ExpSmartTagDef expSmartTagDef = new ExpSmartTagDef(def, m_writer);
                expSmartTagDef.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteAct()
        {
            if (m_shape.Acts == null || m_shape.Acts.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ActConst.ActionVsdx);
            foreach (Act act in m_shape.Acts)
            {
                ExpAct expAct = new ExpAct(act, m_writer);
                expAct.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteChar()
        {
            if (m_shape.Chars == null || m_shape.Chars.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.CharConst.CharVsdx);
            foreach (Char ch in m_shape.Chars)
            {                
                if (ch.FontName.Value == "")
                {
                    new ShapeManipulationHelper(this.m_shape).SetFontNames(this.m_shape.Diagram, ch);
                }

                if (!ch.Font.Ufe.IsDefault)
                {
                    String f = ch.Font.Ufe.F;
                    if (MiscUtils.IsNumber(f))
                    {
                        ch.Font.Ufe.F = "";
                    }

                }
                ExpChar expChar = new ExpChar(ch, m_writer);
                expChar.Write();
            }
            m_writer.WriteEndElement();
        }
       
        public void WriteUser()
        {
            if (m_shape.Users == null || m_shape.Users.Count == 0)
            {
                return;
            }
            User masterUser = null;
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.UserConst.User);
            foreach (User user in m_shape.Users)
            {
                if (m_shape.MasterShape != null && m_shape.MasterShape.Users!=null)
                {
                    masterUser = m_shape.MasterShape.Users.GetUserByName(user.Name);
                }
                ExpUser expUser = new ExpUser(user, m_writer,masterUser);
                expUser.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteProp()
        {
            Prop masterProp = null;
            if (m_shape.Props == null || m_shape.Props.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.PropConst.Property);
            foreach (Prop prop in m_shape.Props)
            {
                if(m_shape.MasterShape != null && m_shape.MasterShape.Props!=null)
                {
                    masterProp = m_shape.MasterShape.Props.GetPropByName(prop.Name);
                }
                ExpProp expProp = new ExpProp(prop, m_writer,masterProp);
                expProp.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteHyperlink()
        {
            if (m_shape.Hyperlinks==null || m_shape.Hyperlinks.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.HyperlinkConst.Hyperlink);
            foreach (Hyperlink link in m_shape.Hyperlinks)
            {
                ExpHyperlink expHyperlink = new ExpHyperlink(link, m_writer);
                expHyperlink.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteThemeProps()
        {
            if (m_shape.ThemeProps == null)
            {
                return;
            }
            ExpThemeProps expCon = new ExpThemeProps(m_shape.ThemeProps, m_writer);
            expCon.Write();
        }

        public void WriteControl()
        {
            if (m_shape.Controls == null || m_shape.Controls.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ControlConst.Control);
            foreach (Control control in m_shape.Controls)
            {
                ExpControl expControl = new ExpControl(control, m_writer);
                expControl.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteConnections()
        {
            if (m_shape.Connections == null || m_shape.Connections.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionConst.Connection);

            foreach (Connection con in m_shape.Connections)
            {
                ExpConnection expCon = new ExpConnection(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteConnectionABCDs()
        {
            if (m_shape.ConnectionABCDs == null || m_shape.ConnectionABCDs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionABCDConst.ConnectionABCD);

            foreach (ConnectionABCD con in m_shape.ConnectionABCDs)
            {
                ExpConnectionABCD expCon = new ExpConnectionABCD(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteField()
        {
            if (m_shape.Fields == null || m_shape.Fields.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.FieldConst.Field);
            m_shape.CalculateFiedsValue();
            foreach (Field field in m_shape.Fields)
            {
                ExpField expField = new ExpField(field, m_writer);
                expField.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WritePara()
        {
            if (m_shape.Paras == null || m_shape.Paras.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ParaConst.ParaVsdx);
            foreach (Para para in m_shape.Paras)
            {
                ExpPara expPara = new ExpPara(para, m_writer);
                expPara.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteForeignData()
        {
            new ExpForeignData(m_shape.ForeignData, m_writer).Write();
        }

        public void WriteForeign()
        {
            if (m_shape.Foreign == null)
            {
                return;
            }
            new ExpForeign(m_shape.Foreign, m_writer).Write();
        }

        public void WriteData1()
        {
            if (m_shape.Data1 == null || m_shape.Data1.Length ==0)
            {
                return;
            }
            m_writer.WriteElementString(DGConst.Data1, m_shape.Data1);
        }
        public void WriteData2()
        {
            if (m_shape.Data2 == null || m_shape.Data2.Length == 0)
            {
                return;
            }
            m_writer.WriteElementString(DGConst.Data2, m_shape.Data2);
        }
        public void WriteData3()
        {
            if (m_shape.Data3 == null || m_shape.Data3.Length == 0)
            {
                return;
            }
            m_writer.WriteElementString(DGConst.Data3, m_shape.Data3);
        }
        public void WriteTab()
        {
            if (m_shape.TabsCollection == null || m_shape.TabsCollection.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.TabsConst.Tabs);
            for (int i = 0;i < m_shape.TabsCollection.Count;i++)
            {
                TabCollection tabs = m_shape.TabsCollection[i];
 
                if (tabs.Count == 0)
                {
                    m_writer.WriteStartElement(VsdxConst.Row);
                    m_writer.WriteAttribute(DGConst.IX, 0);
                    m_writer.WriteEndElement();
                }
                else
                {
                    m_writer.WriteStartElement(VsdxConst.Row);
                    m_writer.WriteAttribute(DGConst.IX, tabs.IX);
                    for (int j = 0; j < tabs.Count; j++)
                    {
                        Tab tab = tabs[j];
                        ExpTab expTab = new ExpTab(tab, m_writer);
                        expTab.Write(j);
                    }
                    m_writer.WriteEndElement();
                }
            }
            m_writer.WriteEndElement();
        }
        public void WriteXForm()
        {
            if (m_shape.XForm == null)
            {
                return;
            }
            new ExpXForm(m_shape.XForm, m_writer).Write();
        }

        public void WriteLine()
        {
            if (m_shape.Line == null)
            {
                return;
            }
            if (m_shape.IsConnector() && m_shape.Line.LineColor.Ufe.F.Length > 5000)
            {
                m_shape.Line.LineColor.Ufe.F = "";
            }
            new ExpLine(m_shape.Line, m_writer).Write();
        }
        public void WriteEvent()
        {
            if (m_shape.Event == null)
            {
                return;
            }
            new ExpEvent(m_shape.Event, m_writer).Write();
        }
        public void WriteFill()
        {
            if (m_shape.Fill == null)
            {
                return;
            }
            new ExpFill(m_shape.Fill, m_writer).Write();
        }
        
        public void WriteGradientFill()
        {
            if (m_shape.Fill == null || m_shape.Fill.GradientFill == null)
            {
                return;
            }
            new ExpGradientFill(m_shape.Fill.GradientFill, m_writer).Write();
        }
        public void WriteGradientLine()
        {
            if (m_shape.Line==null || m_shape.Line.GradientLine == null)
            {
                return;
            }
            new ExpLineGradient(m_shape.Line.GradientLine, m_writer).Write();
        }
        public void WriteXForm1D()
        {
            if (m_shape.XForm1D == null)
            {
                return;
            }
            new ExpXForm1D(m_shape.XForm1D, m_writer).Write();
        }


        public void WriteTextBlock()
        {
            if (m_shape.TextBlock == null)
            {
                return;
            }
            new ExpTextBlock(m_shape.TextBlock, m_writer).Write();
        }


        public void WriteTextXForm()
        {
            if (m_shape.TextXForm == null)
            {
                return;
            }
            new ExpTextXForm(m_shape.TextXForm, m_writer).Write();
        }
        public void WriteLayerMem()
        {
            if (m_shape.LayerMem == null)
            {
                return;
            }
            new ExpLayerMem(m_shape.LayerMem, m_writer).Write();
        }
        public void WriteAlign()
        {
            if (m_shape.Align == null)
            {
                return;
            }
            new ExpAlign(m_shape.Align, m_writer).Write();
        }
        public void WriteProtection()
        {
            if (m_shape.Protection == null)
            {
                return;
            }
            new ExpProtection(m_shape.Protection, m_writer).Write();
        }
        public void WriteHelp()
        {
            if (m_shape.Help == null)
            {
                return;
            }
            new ExpHelp(m_shape.Help, m_writer).Write();
        }
        public void WriteMisc()
        {
            if (m_shape.Misc == null)
            {
                return;
            }
            new ExpMisc(m_shape.Misc, m_writer).Write();
        }
        public void WriteImage()
        {
            if (m_shape.Image == null)
            {
                return;
            }
            new ExpImage(m_shape.Image, m_writer).Write();
        }
        public void WriteGroup()
        {
            if (m_shape.Group == null)
            {
                return;
            }
            new ExpGroup(m_shape.Group, m_writer).Write();
        }

        
        public void WriteLayout()
        {
            if (m_shape.Layout == null)
            {
                return;
            }

            new ExpLayout(m_shape.Layout, m_writer).Write();
        }

        public void WriteGeom()
        {
            if (m_shape.Geoms == null)
            {
                return;
            }
            Geom masterGeom = null;
            foreach (Geom geom in m_shape.Geoms)
            {
                if (m_shape.MasterShape != null)
                {
                    masterGeom = m_shape.MasterShape.Geoms.GetGeom(geom.IX);
                }
                new ExpGeom(geom, m_writer,masterGeom).Write();
            }
        }
        public void WriteText()
        {
            if (m_shape.Text == null)
            {
                return;
            }

            if (!m_shape.Text.IsDefault || m_shape.HasText)
            {
                new ExpText(m_shape.Text, m_writer).Write();
            }
        }
        private void SaveAttributes()
        {
            if (m_shape.ID == 4294967295 && m_shape.Del == BOOL.True &&m_shape.Name.Length ==0 && m_shape.MasterShape == null) 
            {
                return;
            }
            m_writer.WriteAttribute(ShapeConst.ID, m_shape.ID);
            m_writer.WriteBoolAttribute(ShapeConst.Del, m_shape.Del);
         

            if (m_shape.NameU.Length != 0)
            {
                m_writer.WriteAttributeString(ShapeConst.NameU, m_shape.NameU);
            }
            if (m_shape.Name.Length != 0)
            {
                m_writer.WriteAttributeString(ShapeConst.Name, m_shape.Name);
            }
            else
            {
                if (m_shape.NameU.Length != 0)
                {
                    m_writer.WriteAttributeString(ShapeConst.Name, m_shape.NameU);
                }
            }
            m_writer.WriteAttributeString(ShapeConst.Type, MiscUtils.TypeValueToString(m_shape.Type));

            if (m_shape.LineStyle != null)
            {
                m_writer.WriteAttribute(ShapeConst.LineStyle, m_shape.LineStyle.ID);
            }
            if (m_shape.FillStyle != null)
            {
                m_writer.WriteAttribute(ShapeConst.FillStyle, m_shape.FillStyle.ID);
            }
            if (m_shape.TextStyle != null)
            {
                m_writer.WriteAttribute(ShapeConst.TextStyle, m_shape.TextStyle.ID);
            }
            m_writer.WriteAttribute(ShapeConst.UniqueID, m_shape.UniqueID);
            SaveMasterAndMasterShape();
        }

        public void SaveMasterAndMasterShape()
        {
            bool writeMaster = false;
            if (m_shape.Master != null)
            {
                if (((m_shape.ParentShape == null || (m_shape.ParentShape.Master != null && m_shape.ParentShape.Master.ID != m_shape.Master.ID)))
                    || (m_shape.ParentShape != null && m_shape.ParentShape.Master ==null)
                    || ((m_shape.ParentShape == null || (m_shape.ParentShape.Type != TypeValue.Group && m_shape.ParentShape.Master == null)) && m_shape.MasterShape != null && m_shape.MasterShape.ID == m_shape.Master.Shapes[0].ID)) //root shape
                {
                    m_writer.WriteAttribute(ShapeConst.Master, m_shape.Master.ID);
                    writeMaster = true;
                }
            }

            if ( m_shape.MasterShape != null && !writeMaster  && (m_shape.ParentShape != null || (m_shape.Type != TypeValue.Group && m_shape.Type != TypeValue.Foreign)))
            {
                if (m_shape.Master == null || (m_shape.ParentShape != null && (m_shape.ParentShape.Type == TypeValue.Group || m_shape.ParentShape.Master != null)) || m_shape.MasterShape.ID != m_shape.Master.Shapes[0].ID) //not root shape
                {
                    m_writer.WriteAttribute(ShapeConst.MasterShape, m_shape.MasterShape.ID);

                    if (m_shape.ParentShape == null)
                    {
 
                        if (m_shape.LineStyle == null && m_shape.MasterShape.LineStyle != null)
                        {
                            m_writer.WriteAttribute(ShapeConst.LineStyle, m_shape.MasterShape.LineStyle.ID);
                        }
                        if (m_shape.FillStyle == null && m_shape.MasterShape.FillStyle != null)
                        {
                            m_writer.WriteAttribute(ShapeConst.FillStyle, m_shape.MasterShape.FillStyle.ID);
                        }
                        if (m_shape.TextStyle == null && m_shape.MasterShape.TextStyle != null)
                        {
                            m_writer.WriteAttribute(ShapeConst.TextStyle, m_shape.MasterShape.TextStyle.ID);
                        }
                    }
                }
            }
        }
    }
}
