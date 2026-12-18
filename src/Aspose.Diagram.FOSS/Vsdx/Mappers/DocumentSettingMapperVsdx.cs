namespace Aspose.Diagram
{
    internal class DocumentSettingMapperVsdx : VsdxMapper
    {
        private DocumentSettings m_ds;

        public DocumentSettingMapperVsdx(DocumentSettings ds, VsdxXmlHelperR vsdxXmlHelper)
            : base(ds.Node, vsdxXmlHelper)
        {
            m_ds = ds;
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                switch (element.Value)
                {
                    case DocSetConst.GlueSettings:
                        LoadGlueSettings();
                        break;
                    case DocSetConst.SnapSettings:
                        LoadSnapSettings();
                        break;
                    case DocSetConst.SnapExtensions:
                        LoadSnapExtensions();
                        break;
                    case DocSetConst.SnapAngle:
                        LoadSnapAngle();
                        break;
                    case DocSetConst.DynamicGridEnabled:
                        LoadDynamicGridEnabled();
                        break;
                    case DocSetConst.ProtectStyles:
                        LoadProtectStyles();
                        break;
                    case DocSetConst.ProtectShapes:
                        LoadProtectShapes();
                        break;
                    case DocSetConst.ProtectMasters:
                        LoadProtectMasters();
                        break;
                    case DocSetConst.ProtectBkgnds:
                        LoadProtectBkgnds();
                        break;
                    case DocSetConst.CustomMenusFile:
                        LoadCustomMenusFile();
                        break;
                    case DocSetConst.CustomToolbarsFile:
                        LoadCustomToolbarsFile();
                        break;
                    case DocSetConst.AttachedToolbars:
                        LoadAttachedToolbars();
                        break;
                }

            }
        }
        

        protected override void ReadAttributes()
        {
            m_ds.TopPage = XmlHelperR.ReadAttributeInt(DocSetConst.TopPage, m_ds.TopPage);
            m_ds.DefaultTextStyle = XmlHelperR.ReadAttributeInt(DocSetConst.DefaultTextStyle, m_ds.DefaultTextStyle);
            m_ds.DefaultLineStyle = XmlHelperR.ReadAttributeInt(DocSetConst.DefaultLineStyle, m_ds.DefaultLineStyle);
            m_ds.DefaultFillStyle = XmlHelperR.ReadAttributeInt(DocSetConst.DefaultFillStyle, m_ds.DefaultFillStyle);
            m_ds.DefaultGuideStyle = XmlHelperR.ReadAttributeInt(DocSetConst.DefaultGuideStyle, m_ds.DefaultGuideStyle);
        }


        #region Private methods

        #region Load
        public void LoadGlueSettings()
        {
            m_ds.GlueSettings = (GlueSettings)(XmlHelperR.ReadIntValue());
        }
        public void LoadSnapSettings()
        {
            m_ds.SnapSettings = (SnapSettings)(XmlHelperR.ReadIntValue());
        }
        public void LoadSnapExtensions()
        {
            m_ds.SnapExtensions = (SnapExtensions)(XmlHelperR.ReadIntValue());
        }
        public void LoadSnapAngles()
        {

        }
        public void LoadSnapAngle()
        {
            double value = XmlHelperR.ReadDoubleValue();
            m_ds.SnapAngles.Add(value);
        }
        public void LoadDynamicGridEnabled()
        {
            m_ds.DynamicGridEnabled = XmlHelperR.ReadBoolValue();
        }
        public void LoadProtectStyles()
        {
            m_ds.ProtectStyles = XmlHelperR.ReadBoolValue();
        }
        public void LoadProtectShapes()
        {
            m_ds.ProtectShapes = XmlHelperR.ReadBoolValue();
        }
        public void LoadProtectMasters()
        {
            m_ds.ProtectMasters = XmlHelperR.ReadBoolValue();
        }
        public void LoadProtectBkgnds()
        {
            m_ds.ProtectBkgnds = XmlHelperR.ReadBoolValue();
        }
        public void LoadCustomMenusFile()
        {
            m_ds.CustomMenusFile = XmlHelperR.ReadTextValue();
        }
        public void LoadCustomToolbarsFile()
        {
            m_ds.CustomToolbarsFile = XmlHelperR.ReadTextValue();
        }
        public void LoadAttachedToolbars()
        {
            m_ds.AttachedToolbars = XmlHelperR.ReadBase64Value();
        }

        #endregion

        

        #endregion Private methods

    }
}
