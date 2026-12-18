using System;
using System.IO;
using Aspose.Diagram.Saving;
using Aspose.Diagram.Manipulation;
using System.Reflection;
using Aspose.Diagram.Themes;

using Aspose.Diagram.OpenXML;
using System.Collections;

namespace Aspose.Diagram
{
	/// <summary>
	/// Root element of Visio objects hierarchy.
	/// </summary>
    public class Diagram : IDisposable
	{
		#region Private fields
		
		private MasterCollection m_MasterCol;
		private PageCollection m_PageCol;
        private DocumentProperties m_DocumentProps;
        private DocumentSettings m_DocumentSettings;
	    private ColorEntryCollection m_ColorCollection;
        private FontCollection m_FontCollection;
        private StyleSheetCollection m_StyleSheetCol;
	    private DocumentSheet m_DocumentSheet;	  
	    private WindowCollection m_Windows;
	    private EventItemCollection m_EventItems;
	    private HeaderFooter m_HeaderFooter;
 	    private byte[] m_VBProjectData;
 	    private byte[] m_EmailRoutingData;
	    private SolutionXMLCollection m_SolutionXMLs ;
	    private DataConnectionCollection m_DataConnections;
        private string m_RibbonX = ShareConst.Empty;
        private string m_UserCustomUI = ShareConst.Empty;
	    private Validation m_Validation;

        private FacadeMapper m_FacadeMapper;

        private long m_start = ShareConst.LongDefault;
        private string m_FileName = ShareConst.Empty;
        private BOOL m_metric = ShareConst.BoolDefault;
        private long m_buildnum = ShareConst.LongDefault;
        private string m_version = ShareConst.Empty;
        private string m_Xmlns = DiagramConst.xmlns2003;
        private int m_DocLangID = ShareConst.IntDefault;
	    private Node m_Node;

        private ThemeCollection m_ThemeCol;
        private bool m_Dispose = false;
        private bool mIsSavingCustomLinePattern = true;

        internal const int CHANGE_FLAG_SHAPE = 0x01;
        internal const int CHANGE_FLAG_FORMULA = 0x02;
        internal const int CHANGE_FLAG_STYLE = 0x04;
        internal const int CHANGE_FLAG_COPY = 0x08;
        internal const int CHANGE_FLAG_MASTER = 0x10;
        internal const int CHANGE_FLAG_DIAGRAM = 0x20;
        internal const int CHANGE_FLAG_FILEFORMAT = 0x40;

        private int m_ChangedFlags = 0x00;

        #endregion
        

        internal void MarkChanged(int feature)
        {
            m_ChangedFlags |= feature;
        }
        internal bool IsChanged()
        {
            if (m_ChangedFlags != 0)
            {
                return true;
            }
            foreach (Page page in this.Pages)
            {
                if (page.IsChanged())
                {
                    return true;
                }
            }
            return false;
        }
        internal void ClearChanged()
        {
            m_ChangedFlags = 0;
            foreach (Page page in this.Pages)
            {
                page.ClearChanged();
            }
        }
       
        #region Public Constructors 


        public Diagram()
        {
            Init();
            m_FacadeMapper = new FacadeMapper(this,null);
            DiagramMaker.FillDiagramDefaultValues(this);
        }

		/// <summary>
		/// Public class constructor,
        /// loads the diagram from the file. 
		/// </summary>
		/// <param name="filename">The file name.</param>
		public Diagram(string filename)
		{
            Init();
            m_FacadeMapper = new FacadeMapper(this,null);
            FacadeMapper.Load(filename);
        }     

        /// <summary>
        /// static construct for .netcore
        /// </summary>
        static Diagram()
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }


        /// <summary>
        /// Public class constructor,
        /// loads the diagram from the stream. 
        /// </summary>
        /// <param name="stream">The data stream.</param>
        public Diagram(Stream stream)
        {
            Init();
            m_FacadeMapper = new FacadeMapper(this,null);
            FacadeMapper.Load(stream);
		}

        /// <summary>
        /// Public class constructor,
        /// loads the diagram from the file using predefined format.
        /// </summary>
        /// <param name="filename">The file name.</param>
        /// <param name="format">The file format.</param>
        public Diagram(string filename, LoadFileFormat format)
        {
            Init();
            m_FacadeMapper = new FacadeMapper(this,null);
            FacadeMapper.Load(filename, format);

        }

        /// <summary>
        /// Public class constructor,
        /// loads the diagram from the stream using predefined format.
        /// </summary>
        /// <param name="stream">The data stream.</param>
        /// <param name="format">The data <see cref="Aspose.Diagram.LoadFileFormat">load file format</see>.</param>
        public Diagram(Stream stream, LoadFileFormat format)
        {
            Init();
            m_FacadeMapper = new FacadeMapper(this,null);
            FacadeMapper.Load(stream, format);
        }

        /// <summary>
        /// Public class constructor,
        /// loads the diagram from the file using predefined load file options.
        /// </summary>
        /// <param name="filename">The file name.</param>
        /// <param name="options">The data <see cref="Aspose.Diagram.LoadOptions">load options</see>.</param>
        public Diagram(string filename, LoadOptions options)
        {
            Init();
            this.InterruptMonitor = options.InterruptMonitor;
            m_FacadeMapper = new FacadeMapper(this,options);
            FacadeMapper.Load(filename, options.LoadFormat);

            Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        }

        /// <summary>
        /// Public class constructor,
        /// loads the diagram from the stream using predefined load file options.
        /// </summary>
        /// <param name="stream">The data stream.</param>
        /// <param name="options">The data <see cref="Aspose.Diagram.LoadOptions">load options</see>.</param>
        public Diagram(Stream stream, LoadOptions options)
        {
            Init();
            this.InterruptMonitor = options.InterruptMonitor;
            m_FacadeMapper = new FacadeMapper(this,options);
            FacadeMapper.Load(stream, options.LoadFormat);
        }

        #endregion

        #region Save methods

        /// <summary>
        /// Saves the diagram data to the file.
        /// </summary>
        /// <param name="filename">The file name.</param>
        /// <param name="format"><see cref="Aspose.Diagram.SaveFileFormat"/> save file format.</param>
        public void Save(string filename, SaveFileFormat format)
        {
            
                FileStream stream = new FileStream(filename, FileMode.Create, FileAccess.Write);
                try
                {
                    this.Save(stream, SaveOptions.CreateSaveOptions(format));                    
                }

                finally
                {
                    if (stream != null)
                        stream.Close();
                   
                }
        }





        /// <summary>
        /// Saves the diagram data to the stream.
        /// </summary>
        /// <param name="stream">The stream.</param>
        /// <param name="format"><see cref="Aspose.Diagram.SaveFileFormat"/> save file format.</param>
        public void Save(Stream stream, SaveFileFormat format)
        {

            this.Save(stream, SaveOptions.CreateSaveOptions(format));


        }

        /// <summary>
        /// Saves the document to a file using the specified save options.
        /// </summary>
        /// <param name="filename">The file name.</param>
        /// <param name="options"><see cref="Aspose.Diagram.Saving.SaveOptions"/> save diagram options.</param>
        public void Save(string filename, SaveOptions options)
        {
            

                FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write);
                try
                {
                    this.Save(fs, options);

                }
                finally
                {
                    if (fs != null)
                        fs.Close();
                }
            }

        /// <summary>
        /// Saves the diagram to a stream using the specified save options.
        /// </summary>
        /// <param name="stream">The stream.</param>
        /// <param name="options"><see cref="Aspose.Diagram.Saving.SaveOptions"/> save diagram options.</param>
        public void Save(Stream stream, SaveOptions options)
        {
            try
            {
                if (options == null)
                    Except.DiagramException(Resource.GetString("saveoptionserr"));
                
                switch (options.SaveFormat)
                {
                    case SaveFileFormat.Vsdx:
                    case SaveFileFormat.Vstx:
                    case SaveFileFormat.Vssx:
                    case SaveFileFormat.Vsdm:
                    case SaveFileFormat.Vstm:
                    case SaveFileFormat.Vssm:
                        DiagramSaveOptions diagramOptions = (options as DiagramSaveOptions);

                        FacadeMapper.Save(stream, options.SaveFormat);

                        break;
                    
                    
                    default:
                        Except.DiagramException(Resource.GetString("saveoptionsnotsupportederr", options.SaveFormat.ToString()));
                        break;
                }
            }
            finally
            {
            }
        }

#endregion

#region Public methods

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            if (m_Dispose)
            {
                return;
            }
            if (this.m_MasterCol != null)
            {
                m_MasterCol.Dispose();
            }

            m_MasterCol = null;
            if (this.m_PageCol != null)
            {
                m_PageCol.Dispose();
            }
            m_PageCol = null;

            m_DocumentProps = null;
            m_DocumentSettings = null;

            m_ColorCollection = null;
            m_FontCollection = null;
            m_StyleSheetCol = null;
            m_DocumentSheet = null;
            m_Windows = null;
            m_EventItems = null;
            m_HeaderFooter = null;
            m_VBProjectData = null;
            m_EmailRoutingData = null;
            m_SolutionXMLs = null;
            m_DataConnections = null;
            m_RibbonX = null;
            m_UserCustomUI = null;
            m_Validation = null;
            m_FacadeMapper = null;
            m_version = null;
            m_Xmlns = null;
            m_ThemeCol = null;

            this.m_Dispose = true;
            GC.SuppressFinalize(this);
        }



        /// <summary>
        /// Copies Theme from a source Diagram.
        /// </summary>
        ///<param name="source">source diagram.</param>
        public void CopyTheme(Diagram source)
        {
            this.Themes.Clear();
            foreach (Theme theme in source.Themes)
            {
                Theme th = new Theme(this.Themes.Node);
                th.Copy(theme);
                this.Themes.Add(th);
            }
        }

         /// <summary>
		/// Combines another Diagram object.
		/// </summary>
        /// <param name="secondDiagram">Another Diagram object.</param>
        public void Combine(Diagram secondDiagram)
        {
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);
            int maxId = this.Pages.GetMaxId();
            foreach (Master master in secondDiagram.Masters)
            {
                Master newMaster = new Master(this.Masters.Node);
                newMaster = (Master)master.Clone();
                this.Masters.Add(newMaster);
            }

            foreach (Page page in secondDiagram.Pages)
            {
                Page newPage = new Page(this.Pages.Node);
                newPage.Copy(page);
                newPage.NameU = "Page-" + (Pages.Count+1);
                this.Pages.Add(newPage);
                newPage.ID = maxId + 1;
                maxId++;
                if (page.Background == BOOL.True)
                {
                    newPage.Background = BOOL.True;
                    Page p = Pages.GetBackPage(page.ID);
                    if (p != null)
                    {
                        p.BackPage = newPage;
                        p.BackPageID = newPage.ID;
                    }
                }
            }
        }
  
        /// <summary>
        /// Adds master to diagram from source diagram by master's Name or NameU.
        /// </summary>
        /// <param name="srcDiagram">source diagram.</param>
        /// <param name="masterName">Master's Name or NameU.</param>
        /// <returns>The unique ID of the master within masters collection in this diagram.</returns>
        public int AddMaster(Diagram srcDiagram, string masterName)
        {
            this.MarkChanged(Diagram.CHANGE_FLAG_MASTER);
            Master master = srcDiagram.Masters.GetMasterByName(masterName);
            if (master == null)
                Except.DiagramException(Resource.GetString("masternameerr", masterName));
            this.AddDocumentSheetUsers(srcDiagram.DocumentSheet.Users);
            return this.AddMasterToCollection(master);
        }


        /// <summary>
        /// Adds master to diagram from template stream by master's Name or NameU.
        /// </summary>
        /// <param name="templateStream">template stream.</param>
        /// <param name="masterName">Master's Name or NameU.</param>
        /// <returns>The unique ID of the master within masters collection in this diagram.</returns>
        public int AddMaster(Stream templateStream, string masterName)
        {
            this.MarkChanged(Diagram.CHANGE_FLAG_MASTER);
            Diagram template = new Diagram(templateStream);
            Master master = template.Masters.GetMasterByName(masterName);
            if (master == null)
                Except.DiagramException(Resource.GetString("masternameerr", masterName));
            this.AddDocumentSheetUsers(template.DocumentSheet.Users);
            return this.AddMasterToCollection(master);
        }

        /// <summary>
        /// Adds master to diagram from template stream by master's ID.
        /// </summary>
        /// <param name="templateStream">template stream.</param>
        /// <param name="masterID">The unique ID of the master within masters collection in template.</param>
        /// <returns>The unique ID of the master within masters collection in this diagram.</returns>
        public int AddMaster(Stream templateStream, int masterID)
        {
            this.MarkChanged(Diagram.CHANGE_FLAG_MASTER);
            Diagram template = new Diagram(templateStream);
            Master master = template.Masters.GetMaster(masterID);
            if (master == null)
                Except.DiagramException(Resource.GetString("masteriderr", masterID.ToString()));
            this.AddDocumentSheetUsers(template.DocumentSheet.Users);
            return this.AddMasterToCollection(master);
        }

        /// <summary>
        /// Adds master to diagram from template file by master's Name or NameU.
        /// </summary>
        /// <param name="templateFilePath">Path to template file(can be vdx, vst or vsd format).</param>
        /// <param name="masterName">Master's Name or NameU.</param>
        /// <returns>The unique ID of the master within masters collection in this diagram.</returns>
        public int AddMaster(string templateFilePath, string masterName)
        {
            this.MarkChanged(Diagram.CHANGE_FLAG_MASTER);
            Diagram template = new Diagram(templateFilePath);
            Master master = template.Masters.GetMasterByName(masterName);
            if (master == null)
                Except.DiagramException(Resource.GetString("masternameerr", masterName));
            this.AddDocumentSheetUsers(template.DocumentSheet.Users);
            this.RefreshFonts(template.Fonts);
            return this.AddMasterToCollection(master);
        }

        /// <summary>
        /// Adds master to diagram from template file by master's ID.
        /// </summary>
        /// <param name="templateFilePath">Path to template file(can be vdx, vst or vsd format).</param>
        /// <param name="masterID">The unique ID of the master within masters collection in template.</param>
        /// <returns>The unique ID of the master within masters collection in this diagram.</returns>
        public int AddMaster(string templateFilePath, int masterID)
        {
            this.MarkChanged(Diagram.CHANGE_FLAG_MASTER);
            Diagram template = new Diagram(templateFilePath);
            Master master = template.Masters.GetMaster(masterID);
            if (master == null)
                Except.DiagramException(Resource.GetString("masteriderr", masterID.ToString()));
            this.AddDocumentSheetUsers(template.DocumentSheet.Users);
            return this.AddMasterToCollection(master);
        }

        private void AddDocumentSheetUsers(UserCollection templateUsers)
        {
            foreach (User user in templateUsers)
            {
                if (!this.DocumentSheet.Users.ContainsNameU(user.NameU))
                {
                    User newUser = (User)user.Clone();
                    newUser.ID = this.DocumentSheet.Users.Add(newUser) + 1;
                }
            }
        }

        private void RefreshFonts(FontCollection fonts)
        {
            this.Fonts.Clear();
            foreach (Font font in fonts)
            {
                Fonts.Add(font);
            }
        }
        private void AddMasterTable(Shape shape,Hashtable mastertable)
        {
            if (shape.Master != null && !mastertable.Contains(shape.Master.ID))
            {
                mastertable.Add(shape.Master.ID, shape.Master);
            }
            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    AddMasterTable(child, mastertable);
                }
            }
        }
        private void AddStyleIdTable(StyleSheet style, Hashtable styletable)
        {
            if (style != null)
            {
                if(!styletable.Contains(style.ID))
                {
                    styletable.Add(style.ID, style);
                }
                else
                {
                    AddStyleIdTable(style.FillStyle, styletable);                    
                }
            }
        }

        private void AddStyleTable(Shape shape, Hashtable styletable)
        {
            AddStyleIdTable(shape.FillStyle, styletable);
            AddStyleIdTable(shape.LineStyle, styletable);
            AddStyleIdTable(shape.TextStyle, styletable);
            if (shape.MasterShape != null)
            {
                AddStyleIdTable(shape.MasterShape.FillStyle, styletable);
                AddStyleIdTable(shape.MasterShape.LineStyle, styletable);
                AddStyleIdTable(shape.MasterShape.TextStyle, styletable);
            }
            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    AddStyleTable(child, styletable);
                }
            }
            
        }


        /// <summary>
        ///Indicates whether this diagram has hidden information.
        /// </summary>
        public bool HasHiddenInfo()
        {
            Hashtable mastertable = new Hashtable();
            Hashtable removeMaster = new Hashtable();
            Hashtable styletable = new Hashtable();
            Hashtable removeStyle = new Hashtable();
            bool isFindStyle = false;
            bool isFindMaster = false;

            foreach (Page page in this.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True)
                    {
                        return true;
                    }
                    AddMasterTable(shape, mastertable);
                    AddStyleTable(shape, styletable);
                }
            }
    

            foreach (Master master in this.Masters)
            {
                isFindMaster = false;
                foreach (int id in mastertable.Keys)
                {
                    if (master.ID == id) //find
                    {
                        isFindMaster = true;
                        continue;
                    }
                }
                if (!isFindMaster)
                {
                    removeMaster.Add(master.ID, master);
                }

            }

            if (removeMaster.Count > 0)
            {
                return true;
            }

            foreach (StyleSheet style in this.StyleSheets)
            {
                isFindStyle = false;
                if (styletable.Count > 0)
                {
                    foreach (int id in styletable.Keys)
                    {
                        if (style.ID == id) //find
                        {
                            isFindStyle = true;
                            continue;
                        }
                    }
                    if (!isFindStyle && style.ID > 6)
                    {
                        removeStyle.Add(style.ID, style);
                    }
                }

            }

            if (removeStyle.Count > 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Remove unused information
        /// </summary>
        /// <param name="item">RemoveHiddenInfoItem.</param>
        public void RemoveHiddenInformation(int item)
        {
            Hashtable mastertable = new Hashtable();
            Hashtable removeMaster = new Hashtable();
            Hashtable styletable = new Hashtable();
            Hashtable removeStyle = new Hashtable();
            bool isFindStyle = false;
            bool isFindMaster = false;
            this.MarkChanged(Page.CHANGE_FLAG_PAGE);

            if ((((int)item) & 0x01) != 0) //Personal info
            {
                this.DocumentProps.Creator = "";
                this.DocumentProps.Company = "";
                this.DocumentProps.Title = "";
                this.DocumentProps.Manager = "";
                this.DocumentProps.Keywords = "";
            }

            if ((((int)item) & 0x02) != 0) //shape
            {
                foreach (Page page in this.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.True)
                        {
                            page.Shapes.Remove(shape);
                        }
                    }
                }
            }


            if ((((int)item) & 0x04) != 0) //master
            {
                foreach (Page page in this.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        AddMasterTable(shape, mastertable);
                    }
                }
                                 
                foreach (Master master in this.Masters)
                {
                    isFindMaster = false;
                    foreach (int id in mastertable.Keys)
                    {
                        if (master.ID == id) //find
                        {
                            isFindMaster = true;
                            continue;
                        }
                    }
                    if (!isFindMaster)
                    {
                        removeMaster.Add(master.ID, master);
                    }
                 
                }
                foreach (Master master in removeMaster.Values)
                {
                    this.Masters.Remove(master);                  
                }
                
            }
            if ((((int)item) & 0x08) != 0) //styles
            {
                foreach (Page page in this.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        AddStyleTable(shape, styletable);
                    }
                }

                foreach (StyleSheet style in this.StyleSheets)
                {
                    isFindStyle = false;
                    if (styletable.Count > 0)
                    {
                        foreach (int id in styletable.Keys)
                        {
                            if (style.ID == id) //find
                            {
                                isFindStyle = true;
                                continue;
                            }
                        }
                        if (!isFindStyle && style.ID > 6)
                        {
                            removeStyle.Add(style.ID, style);
                        }
                    }

                }
                foreach (StyleSheet style in removeStyle.Values)
                {
                    this.StyleSheets.Remove(style);
                }
            }

        }


        /// <summary>
        /// Get unused Styles
        /// </summary>
        public StyleSheetCollection GetUnusedStyles()
        {
            Hashtable styletable = new Hashtable();
            Hashtable removeStyle = new Hashtable();
            bool isFindStyle = false;
            StyleSheetCollection unused = new StyleSheetCollection(Node);

            foreach (Page page in this.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.FillStyle != null)
                    {
                        styletable.Add(shape.FillStyle.ID, shape);
                    }
                    else if (shape.LineStyle != null)
                    {
                        styletable.Add(shape.FillStyle.ID, shape);
                    }
                    else if (shape.TextStyle != null)
                    {
                        styletable.Add(shape.FillStyle.ID, shape);
                    }
                    else
                    {
                        if (shape.MasterShape != null)
                        {
                            if (shape.MasterShape.FillStyle != null)
                            {
                                styletable.Add(shape.MasterShape.FillStyle.ID, shape);
                            }
                            else if (shape.MasterShape.LineStyle != null)
                            {
                                styletable.Add(shape.MasterShape.FillStyle.ID, shape);
                            }
                            else if (shape.MasterShape.TextStyle != null)
                            {
                                styletable.Add(shape.MasterShape.FillStyle.ID, shape);
                            }
                        }

                    }
                }
            }

            foreach (StyleSheet style in this.StyleSheets)
            {
                isFindStyle = false;
                foreach (int id in styletable.Keys)
                {
                    if (style.ID == id) //find
                    {
                        isFindStyle = true;
                        continue;
                    }
                }
                if (!isFindStyle && style.ID > 6)
                {
                    unused.Add(style);
                }
                
            }
            return unused;
        }


        /// <summary>
        /// Adds shape created by master to specific page.
        /// </summary>
        /// <param name="newShape">New shape object<see cref="Aspose.Diagram.Shape"/>.</param>
        /// <param name="masterName">Master's name.</param>
        /// <param name="pageNumber">Index of page.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(Shape newShape, string masterName,int pageNumber)
        {
            if (!this.Pages.IsExist(pageNumber))
                Except.DiagramException(Resource.GetString("pageoutofrangeerr", pageNumber.ToString()));
            return this.Pages[pageNumber].AddShape(newShape, masterName);
        }

        /// <summary>
        /// Adds shape created by master on page with defined PinX and PinY.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="masterName">Master's name.</param>
        /// <param name="pageNumber">Index of page.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY, string masterName, int pageNumber)
        {
            if (!this.Pages.IsExist(pageNumber))
                Except.DiagramException(Resource.GetString("pageoutofrangeerr", pageNumber.ToString()));
            return this.Pages[pageNumber].AddShape(pinX, pinY, masterName);
        }

        /// <summary>
        /// Adds shape created by master on page with defined PinX,PinY,Width and Height.
        /// </summary>
        /// <param name="pinX">Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="pinY">Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the page.</param>
        /// <param name="width">Specifies the width of the shape in inches.</param>
        /// <param name="height">Specifies the height of the shape in inches.</param>
        /// <param name="masterName">Master's name.</param>
        /// <param name="pageNumber">Index of page.</param>
        /// <returns>The unique ID of the shape within shapes collection on the specified page.</returns>
        public long AddShape(double pinX, double pinY, double width, double height, 
            string masterName, int pageNumber)
        {
            if (!this.Pages.IsExist(pageNumber))
                Except.DiagramException(Resource.GetString("pageoutofrangeerr", pageNumber.ToString()));
            return this.Pages[pageNumber].AddShape(pinX, pinY, width, height, masterName);
        }

#endregion Public methods

#region Public properties

        /// <summary>
        ///  Whether to use metric units in the drawing. Set this attribute to True (1) to use metric units; set it to False (0) to use English units.
        /// </summary>
        public BOOL Metric
        {
            get { return m_metric; }
            set { m_metric = value; }
        }


        /// <summary>
        ///  The version number of the Visio instance. Microsoft Visio 2010 = 14.
        /// </summary>
        public string Version
        {
            get { return m_version; }
            set { m_version = value; }
        }

        /// <summary>
        /// The unique ID of the user-interface language the user has specified in Microsoft Office 2010 Language Preferences.
        /// </summary>
        public int DocLangID
        {
            get { return m_DocLangID; }
            set { m_DocLangID = value; }
        }

		/// <summary>
		/// Collection StyleSheet objects.
		/// </summary>
		public StyleSheetCollection StyleSheets
		{
			get
			{
				return m_StyleSheetCol;
			}
		}

		/// <summary>
		/// Collection Master objects.
		/// </summary>
		public MasterCollection Masters
		{
			get
			{
				return m_MasterCol;
			}
		}
		
		/// <summary>
		/// Collection Page objects.
		/// </summary>
		public PageCollection Pages
		{
			get
			{
				return m_PageCol;
			}
		}

        /// <summary>
        /// Contains document property elements such as the document's title, author, and so on.
        /// </summary>
        public DocumentProperties DocumentProps
        {
            get { return m_DocumentProps; }
        }

        /// <summary>
        /// Contains elements that specify document settings.
        /// </summary>
        public DocumentSettings DocumentSettings
        {
            get { return m_DocumentSettings; }
        }

        /// <summary>
        /// Contains the document's color table. Each document contains a single color table, 
        /// which lists the 24 standard colors that are available for application to objects 
        /// such as shapes, text, and layers in the document.
        /// </summary>
        public ColorEntryCollection Colors
        {
            get { return m_ColorCollection; }
        }

        /// <summary>
        /// Contains a collection of Font elements
        /// </summary>
        public FontCollection Fonts
        {
            get { return m_FontCollection; }
        }
        /// <summary>
        /// Specifies a document's ShapeSheet structure.
        /// </summary>
	    public DocumentSheet DocumentSheet
	    {
	        get { return m_DocumentSheet; }
	    }

        /// <summary>
        /// Specifies the active page
        /// </summary>
        public Page ActivePage
        {
            get
            {
                int pageId = this.DocumentSettings.TopPage;
                return this.Pages.GetPage(pageId); 
            }
        }


	    /// <summary>
	    /// Contains the Window elements for a document.
	    /// </summary>
	    public WindowCollection Windows
	    {
	        get { return m_Windows; }
	    }

	    /// <summary>
	    /// Contains an EventItem element for each event to which an object should respond.
	    /// </summary>
	    public EventItemCollection EventItems
	    {
	        get { return m_EventItems; }
	    }

	    /// <summary>
	    /// Contains elements for a document's header and footer.
	    /// </summary>
	    public HeaderFooter HeaderFooter
	    {
	        get { return m_HeaderFooter; }
	    }


	    /// <summary>
	    /// Contains the DataConnection elements for the document.
	    /// </summary>
	    public DataConnectionCollection DataConnections
	    {
	        get { return m_DataConnections; }
	    }


	    /// <summary>
	    /// The Ribbon XML string that is passed to the document to customize the ribbon user interface.
	    /// </summary>
	    public string RibbonX
	    {
	        get { return m_RibbonX; }
	        set { m_RibbonX = value; }
	    }

	    /// <summary>
	    /// The Ribbon XML string that is passed to the document to customize the Quick Access toolbar or the ribbon.
	    /// </summary>
	    public string UserCustomUI
	    {
	        get { return m_UserCustomUI; }
	        set { m_UserCustomUI = value; }
	    }

	    /// <summary>
	    /// Stores information about diagram validation for the document.
	    /// </summary>
	    public Validation Validation
	    {
	        get { return m_Validation; }
	    }

        /// <summary>
        /// XML value.
        /// </summary>
        public SolutionXMLCollection SolutionXMLs
        {
            get { return m_SolutionXMLs; }
        }
        

        private AbstractInterruptMonitor m_InterruptMonitor;
        internal void CheckInterrupted()
        {
            if (m_InterruptMonitor != null)
            {
                m_InterruptMonitor.CheckInterrupt();
            }
        }
        /// <summary>
        /// Gets and sets the interrupt monitor.
        /// </summary>
        public AbstractInterruptMonitor InterruptMonitor
        {
            get { return m_InterruptMonitor; }
            set { m_InterruptMonitor = value; }
        }


        internal DataKeepWhole OpenXMLKeepData = null;


        
	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.Document; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get { return false; }
        }

	    internal FacadeMapper FacadeMapper
	    {
	        get { return m_FacadeMapper; }
	    }

        internal ThemeCollection Themes
        {
            get { return m_ThemeCol; }
        }

#endregion

#region Private methods
       
        private void Init()
        {
            m_Node = new DiagramNode(this);
            m_StyleSheetCol = new StyleSheetCollection(Node);
            m_MasterCol = new MasterCollection(Node);
            m_PageCol = new PageCollection(Node);
            m_DocumentProps = new DocumentProperties(Node);
            m_DocumentSettings = new DocumentSettings(Node);
            m_FontCollection = new FontCollection(Node);
            m_ColorCollection = new ColorEntryCollection(Node);
            m_DocumentSheet = new DocumentSheet(Node);
            m_Windows = new WindowCollection(Node);
            m_EventItems = new EventItemCollection(Node);
            m_HeaderFooter = new HeaderFooter(Node);
            m_DataConnections = new DataConnectionCollection(Node);
            m_Validation = new Validation(Node);
            m_ThemeCol = new ThemeCollection(Node);
            m_SolutionXMLs = new SolutionXMLCollection(Node);
        }

        
        private int AddMasterToCollection(Master master)
        {
            Master nativeMaster = this.Masters.GetMasterByName(master.Name);
            if (nativeMaster == null)
                nativeMaster = this.Masters.GetMasterByName(master.NameU);
            if (nativeMaster != null)
                return nativeMaster.ID;
            else
                return MastersHelper.AddMaster(this, master);
        }

#endregion

#region Internal Class

        internal class DiagramNode : Node
        {
#region Private fields
            private Diagram m_obj;
#endregion

#region Public Constructors
            internal DiagramNode(Diagram obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DiagramNode(Diagram obj)
                : this(obj, null)
            {
            }
#endregion

#region Public Properties
            internal override bool IsDefault
            {
                get { return Obj.IsDefault; }
            }

            internal Diagram Obj
            {
                get { return m_obj; }
            }

#endregion
        }
#endregion
	}
}
