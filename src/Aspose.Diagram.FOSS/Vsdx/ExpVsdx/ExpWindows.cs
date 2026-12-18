using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram.OpenXML
{
    /// <summary>
    /// Write Windows for vsdx
    /// </summary>
    class ExpWindows
    {
        private WindowCollection m_windows;

        internal ExpWindows(WindowCollection windows)
        {
            m_windows = windows;
        }
        internal void Write(XmlTextWriter writer)
        {

            writer.WriteStartDocument(false);

            writer.WriteStartElement("Windows");
            WriteRootAttr(writer);


            foreach (Window window in m_windows)
            {
                WriteWindow(window,writer);
            }
            writer.WriteEndElement(); // end of root element
            writer.WriteEndDocument();

            writer.Flush();
        }
        private void WriteRootAttr(XmlTextWriter writer)
        {
            if (m_windows.ClientWidth < 0)
            {
                writer.WriteAttributeString(WindowConst.ClientWidth, "0");   
            }
            else
            {
                writer.WriteAttributeString(WindowConst.ClientWidth, MiscUtils.IntToString(m_windows.ClientWidth));

            }
            if (m_windows.ClientHeight < 0)
            {
                writer.WriteAttributeString(WindowConst.ClientHeight, "0");
            }
            else
            {
                writer.WriteAttributeString(WindowConst.ClientHeight, MiscUtils.IntToString(m_windows.ClientHeight));

            }

            VSDXWriterHelper.WriteNameSpaceAttribute(writer);

        }

        private void WriteWindow(Window window, XmlTextWriter writer)
        {
            writer.WriteStartElement(WindowConst.Window);
            SaveAttributes(window,writer);

            writer.WriteElementString(WindowConst.StencilGroup,window.StencilGroup);
            writer.WriteElementValue(WindowConst.StencilGroupPos, window.StencilGroupPos);
            writer.WriteElementBool(WindowConst.ShowRulers, window.ShowRulers);
            writer.WriteElementBool(WindowConst.ShowGrid, window.ShowGrid);
            writer.WriteElementBool(WindowConst.ShowPageBreaks, window.ShowPageBreaks);
            writer.WriteElementBool(WindowConst.ShowGuides, window.ShowGuides);
            writer.WriteElementBool(WindowConst.ShowConnectionPoints, window.ShowConnectionPoints);
            writer.WriteElementValue(WindowConst.GlueSettings, (int)window.GlueSettings);
            writer.WriteElementValue(WindowConst.SnapSettings, (int)window.SnapSettings);
            writer.WriteElementValue(WindowConst.SnapExtensions, (int)window.SnapExtensions);
            SaveSnapAngles(window,writer);
            writer.WriteElementBool(WindowConst.DynamicGridEnabled, window.DynamicGridEnabled);
            writer.WriteElementValue(WindowConst.TabSplitterPos, window.TabSplitterPos);
            writer.WriteEndElement();
        }
        public void SaveSnapAngles(Window window, XmlTextWriter writer)
        {
            if (!window.SnapAngles.IsDefault)
            {
                writer.WriteStartElement(WindowConst.SnapAngles);
                foreach (double value in window.SnapAngles)
                {
                    writer.WriteElementValue(WindowConst.SnapAngle, value);
                }
                writer.WriteEndElement();
            }
        }

        private void SaveAttributes(Window window,XmlTextWriter writer)
        {
            writer.WriteAttribute(WindowConst.ID, window.ID);
            writer.WriteAttributeString(WindowConst.WindowType, MiscUtils.WindowTypeValueToString(window.WindowType));
            writer.WriteAttribute(WindowConst.WindowState, (int)window.WindowState);
            writer.WriteAttributeString(WindowConst.Document, window.Document);
            writer.WriteAttribute(WindowConst.WindowLeft, window.WindowLeft);
            writer.WriteAttribute(WindowConst.WindowTop, window.WindowTop);
            writer.WriteAttribute(WindowConst.WindowWidth, window.WindowWidth);
            writer.WriteAttribute(WindowConst.WindowHeight, window.WindowHeight);
            if (window.Master != null)
            {
                writer.WriteAttribute(WindowConst.Master, window.Master.ID);
            }
            writer.WriteAttributeString(WindowConst.ContainerType, MiscUtils.ContainerTypeValueToString(window.ContainerType));
            writer.WriteAttribute(WindowConst.Container, window.Container);
            writer.WriteAttribute(WindowConst.Sheet, window.Sheet);
            writer.WriteBoolAttribute(WindowConst.ReadOnly, window.ReadOnly);
            writer.WriteAttribute(WindowConst.ParentWindow, window.ParentWindow);
            if (window.Page != null)
            {
                writer.WriteAttribute(WindowConst.Page, window.Page.ID);
            }
            writer.WriteAttribute(WindowConst.ViewScale, window.ViewScale);
            writer.WriteAttribute(WindowConst.ViewCenterX, window.ViewCenterX);
            writer.WriteAttribute(WindowConst.ViewCenterY, window.ViewCenterY);
        }

    }
}
