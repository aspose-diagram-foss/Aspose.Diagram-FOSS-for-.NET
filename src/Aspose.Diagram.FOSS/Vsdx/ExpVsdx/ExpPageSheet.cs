namespace Aspose.Diagram.OpenXML
{
    class ExpPageSheet
    {
        private PageSheet m_pageSheet;
        private XmlTextWriter m_writer;
        internal ExpPageSheet(PageSheet ps, XmlTextWriter writer)
        {
            m_pageSheet = ps;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(PageSheetConst.PageSheet);
            SaveAttributes(m_pageSheet);

            WriteXForm();
            WritePageProps();
            WriteThemeProps();
            WriteRulerGrid();
            WritePageLayout();
            WritePrintProps();
            WriteScratch();
            WriteConnections();
            WriteConnectionABCDs();
            WriteAct();
            WriteLayer();
            WriteUsers();
            WriteProps();
            WriteHyperlinks();
            WriteSmartTagDefs();
            WriteAnnotations();
            WriteForeignData();
            m_writer.WriteEndElement();
        }
        private void SaveAttributes(PageSheet pageSheet)
        {
            m_writer.WriteAttribute(PageSheetConst.UniqueID, pageSheet.UniqueID);
            if (m_pageSheet.FillStyle != null)
            {
                m_writer.WriteAttribute(PageSheetConst.FillStyle, pageSheet.FillStyle.ID);
            }
            if (m_pageSheet.LineStyle != null)
            {
                m_writer.WriteAttribute(PageSheetConst.LineStyle, pageSheet.LineStyle.ID);
            }
            if (m_pageSheet.TextStyle != null)
            {
                m_writer.WriteAttribute(PageSheetConst.TextStyle, pageSheet.TextStyle.ID);
            }

        }
        private void WritePageProps()
        {
            ExpPageProps expPageProps = new ExpPageProps(m_pageSheet.PageProps, m_writer);
            expPageProps.Write();
        }
        private void WriteXForm()
        {
            ExpXForm expXform = new ExpXForm(m_pageSheet.XForm, m_writer);
            expXform.Write();
        }

        private void WriteRulerGrid()
        {
            if (m_pageSheet.RulerGrid.IsDefault)
                return;
            ExpRulerGrid expRulerGrid = new ExpRulerGrid(m_pageSheet.RulerGrid, m_writer);
            expRulerGrid.Write();
        }
        private void WritePageLayout()
        {
            ExpPageLayout expPageLayout = new ExpPageLayout(m_pageSheet.PageLayout, m_writer);
            expPageLayout.Write();
        }
        private void WritePrintProps()
        {
            ExpPrintProps expPrintProps = new ExpPrintProps(m_pageSheet.PrintProps, m_writer);
            expPrintProps.Write();
        }
        private void WriteScratch()
        {
            if (m_pageSheet.Scratchs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ScratchConst.Scratch);
            foreach (Scratch scratch in m_pageSheet.Scratchs)
            {
                ExpScratch expDoc = new ExpScratch(scratch, m_writer);
                expDoc.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteConnections()
        {
            if (m_pageSheet.Connections.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionConst.Connection);

            foreach (Connection con in m_pageSheet.Connections)
            {
                ExpConnection expCon = new ExpConnection(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteConnectionABCDs()
        {
            if (m_pageSheet.ConnectionABCDs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ConnectionABCDConst.ConnectionABCD);
            foreach (ConnectionABCD con in m_pageSheet.ConnectionABCDs)
            {
                ExpConnectionABCD expCon = new ExpConnectionABCD(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteAct()
        {
            if (m_pageSheet.Acts.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.ActConst.ActionVsdx);
            foreach (Act act in m_pageSheet.Acts)
            {
                ExpAct expAct = new ExpAct(act, m_writer);
                expAct.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteLayer()
        {
            if (m_pageSheet.Layers.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.LayerConst.Layer);

            foreach (Layer layer in m_pageSheet.Layers)
            {
                ExpLayer expLayer = new ExpLayer(layer, m_writer);
                expLayer.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteUsers()
        {
            if (m_pageSheet.Users.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.UserConst.User);

            foreach (User user in m_pageSheet.Users)
            {
                ExpUser expUser = new ExpUser(user, m_writer,null);
                expUser.Write();
            }
            m_writer.WriteEndElement();
        }
        public void WriteProps()
        {
            if (m_pageSheet.Props.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.PropConst.Property);
            foreach (Prop prop in m_pageSheet.Props)
            {
                ExpProp expProp = new ExpProp(prop, m_writer,null);
                expProp.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteHyperlinks()
        {
            if (m_pageSheet.Hyperlinks.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.HyperlinkConst.Hyperlink);
            foreach (Hyperlink link in m_pageSheet.Hyperlinks)
            {
                ExpHyperlink expHyperlink = new ExpHyperlink(link, m_writer);
                expHyperlink.Write();
            }
            m_writer.WriteEndElement();
        }

        private void WriteThemeProps()
        {
            ExpThemeProps expCon = new ExpThemeProps(m_pageSheet.ThemeProps, m_writer);
            expCon.Write();
        }
        public void WriteSmartTagDefs()
        {
            if (m_pageSheet.SmartTagDefs.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.SmartTagDefConst.SmartTagDef);
            foreach (SmartTagDef def in m_pageSheet.SmartTagDefs)
            {
                ExpSmartTagDef expSmartTagDef = new ExpSmartTagDef(def, m_writer);
                expSmartTagDef.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteAnnotations()
        {
            if (m_pageSheet.Annotations.Count == 0)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Section);
            m_writer.WriteAttributeString(VsdxConst.N, DGConst.AnnotationConst.Annotation);
            foreach (Annotation an in m_pageSheet.Annotations)
            {
                ExpAnnotation expAn = new ExpAnnotation(an, m_writer);
                expAn.Write();
            }
            m_writer.WriteEndElement();
        }

        private void WriteForeignData()
        {
            ExpForeignData expForeignData = new ExpForeignData(m_pageSheet.ForeignData, m_writer);
            expForeignData.Write();
        }
    }
}
