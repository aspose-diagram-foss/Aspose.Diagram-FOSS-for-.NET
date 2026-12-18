namespace Aspose.Diagram
{

    /// <summary>
	/// Contains elements that specify document settings.
	/// </summary>
	public class DocumentSettings
	{
		#region Private fields

        private int m_TopPage = ShareConst.IntDefault;
        private int m_DefaultTextStyle = ShareConst.IntDefault;
        private int m_DefaultLineStyle = ShareConst.IntDefault;
        private int m_DefaultFillStyle = ShareConst.IntDefault;
        private int m_DefaultGuideStyle = ShareConst.IntDefault;
        private GlueSettings m_GlueSettings = GlueSettings.Undefined;
        private SnapSettings m_SnapSettings = SnapSettings.Undefined;
        private SnapExtensions m_SnapExtensions = SnapExtensions.Undefined; 
        private FloatPointNumCollection m_SnapAngles = new FloatPointNumCollection();
        private BOOL m_DynamicGridEnabled = ShareConst.BoolDefault;
        private BOOL m_ProtectStyles = ShareConst.BoolDefault;
        private BOOL m_ProtectShapes = ShareConst.BoolDefault;
        private BOOL m_ProtectMasters = ShareConst.BoolDefault;
        private BOOL m_ProtectBkgnds = ShareConst.BoolDefault;
        private string m_CustomMenusFile = ShareConst.Empty;
        private string m_CustomToolbarsFile = ShareConst.Empty;
        private byte[] m_AttachedToolbars = null;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal DocumentSettings(Node parent)
		{
            m_Node = new DocumentSettingsNode(this, parent);
		}
		#endregion

		#region Public properties


        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DocSetConst.DocumentSettings; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_TopPage == ShareConst.IntDefault &&
                       m_DefaultTextStyle == ShareConst.IntDefault &&
                       m_DefaultLineStyle == ShareConst.IntDefault &&
                       m_DefaultFillStyle == ShareConst.IntDefault &&
                       m_DefaultGuideStyle == ShareConst.IntDefault &&
                       m_GlueSettings == GlueSettings.Undefined &&
                       m_SnapSettings == SnapSettings.Undefined &&
                       m_SnapExtensions == SnapExtensions.Undefined &&
                       m_SnapAngles.Count == 0 &&
                       m_DynamicGridEnabled == ShareConst.BoolDefault &&
                       m_ProtectStyles == ShareConst.BoolDefault &&
                       m_ProtectShapes == ShareConst.BoolDefault &&
                       m_ProtectMasters == ShareConst.BoolDefault &&
                       m_ProtectBkgnds == ShareConst.BoolDefault &&
                       m_CustomMenusFile == ShareConst.Empty &&
                       m_CustomToolbarsFile == ShareConst.Empty &&
                       m_AttachedToolbars == null;
            }
        }

        private Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
                (Diagram.DiagramNode)this.Node.Parent;
            return (Diagram)diagramNode.Obj;
        }

        /// <summary>
        /// Specifies the ID of the page that should be displayed when the document is opened by Microsoft Visio.
        /// </summary>
        public int TopPage
        {
            get { return m_TopPage; }
            set 
            { 
                m_TopPage = value;
                Diagram diagram = GetDiagram();
                if (diagram != null && diagram.Windows.Count >= 1)
                {
                    diagram.Windows[0].Page = diagram.Pages.GetPage(m_TopPage);
                }
            }
        }

        /// <summary>
        /// Specifies the ID of a StyleSheet element. The next time the user creates a shape using a drawing tool, the shape inherits its text style from the specified StyleSheet element.
        /// </summary>
        public int DefaultTextStyle
        {
            get { return m_DefaultTextStyle; }
            set { m_DefaultTextStyle = value; }
        }

        /// <summary>
        /// Specifies the ID of a StyleSheet element. The next time the user creates a shape using a drawing tool, the shape inherits its line style from the specified StyleSheet element.
        /// </summary>
        public int DefaultLineStyle
        {
            get { return m_DefaultLineStyle; }
            set { m_DefaultLineStyle = value; }
        }

        /// <summary>
        /// Specifies the ID of a StyleSheet element. The next time the user creates a shape using a drawing tool, the shape inherits its fill style from the specified StyleSheet element.
        /// </summary>
        public int DefaultFillStyle
        {
            get { return m_DefaultFillStyle; }
            set { m_DefaultFillStyle = value; }
        }

        /// <summary>
        ///  Specifies the ID of a StyleSheet element. The next time the user creates a guide, the guide inherits its guide style from the specified StyleSheet element.
        /// </summary>
        public int DefaultGuideStyle
        {
            get { return m_DefaultGuideStyle; }
            set { m_DefaultGuideStyle = value; }
        }
  
        /// <summary>
        /// Specifies the objects that shapes glue to when glue is enabled in the document.
        /// </summary>
        public GlueSettings GlueSettings
        {
            get { return m_GlueSettings; }
            set { m_GlueSettings = value; }
        }

        /// <summary>
        /// Specifies the objects that shapes snap to when snap is active in the window.
        /// </summary>
        public SnapSettings SnapSettings
        {
            get { return m_SnapSettings; }
            set { m_SnapSettings = value; }
        }

        /// <summary>
        /// Specifies whether a specific snap extension setting is enabled or disabled for the active window.
        /// </summary>
        public SnapExtensions SnapExtensions
        {
            get { return m_SnapExtensions; }
            set { m_SnapExtensions = value; }
        }

        /// <summary>
        /// Contains a collection of SnapAngle elements.
        /// </summary>
        public FloatPointNumCollection SnapAngles
        {
            get { return m_SnapAngles; }
            set { m_SnapAngles = value; }
        }

        /// <summary>
        /// Specifies whether the dynamic grid feature is enabled for a document or window.
        /// </summary>
        public BOOL DynamicGridEnabled
        {
            get { return m_DynamicGridEnabled; }
            set { m_DynamicGridEnabled = value; }
        }

        /// <summary>
        /// Specifies whether the user is prevented from creating or editing styles. However, regardless of this setting, the user can still apply styles.
        /// </summary>
        public BOOL ProtectStyles
        {
            get { return m_ProtectStyles; }
            set { m_ProtectStyles = value; }
        }

        /// <summary>
        /// Specifies whether the user is prevented from selecting shapes that have their LockSelect element set to 1.
        /// </summary>
        public BOOL ProtectShapes
        {
            get { return m_ProtectShapes; }
            set { m_ProtectShapes = value; }
        }

        /// <summary>
        /// Specifies whether the user is prevented from creating, editing, or deleting masters. Regardless of this setting, the user can still create instances of masters.
        /// </summary>
        public BOOL ProtectMasters
        {
            get { return m_ProtectMasters; }
            set { m_ProtectMasters = value; }
        }

        /// <summary>
        /// Specifies whether the user is prevented from deleting or editing background pages.
        /// </summary>
        public BOOL ProtectBkgnds
        {
            get { return m_ProtectBkgnds; }
            set { m_ProtectBkgnds = value; }
        }

        /// <summary>
        /// Contains the name of the Microsoft Visio user interface (.vsu) file that defines custom menus and accelerators for a document.
        /// </summary>
        public string CustomMenusFile
        {
            get { return m_CustomMenusFile; }
            set { m_CustomMenusFile = value; }
        }

        /// <summary>
        /// Contains the name of the Microsoft Visio user interface (.vsu) file that defines custom toolbars and status bars for a document.
        /// </summary>
        public string CustomToolbarsFile
        {
            get { return m_CustomToolbarsFile; }
            set { m_CustomToolbarsFile = value; }
        }

        /// <summary>
        /// A MIME (Multipurpose Internet Mail Extensions) encoded Microsoft Visio user interface (VSU) file representing custom toolbars.
        /// </summary>
        public byte[] AttachedToolbars
        {
            get { return m_AttachedToolbars; }
            set { m_AttachedToolbars = value; }
        }


#endregion
        #region Internal Class

        internal class DocumentSettingsNode : Node
        {
            #region Private fields
            private DocumentSettings m_obj;
            #endregion

            #region Public Constructors
            internal DocumentSettingsNode(DocumentSettings obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DocumentSettingsNode(DocumentSettings obj)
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
        }
        #endregion
	}
}
