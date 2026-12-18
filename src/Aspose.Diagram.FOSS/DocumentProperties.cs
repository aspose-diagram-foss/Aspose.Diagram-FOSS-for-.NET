using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Contains document property elements such as the document's title, author, and so on.
	/// </summary>
    public class DocumentProperties
	{
		#region Private fields
        private string m_Title = ShareConst.Empty;
        private string m_Subject = ShareConst.Empty;
        private string m_Creator = ShareConst.Empty;
        private string m_Manager = ShareConst.Empty;
        private string m_Company = ShareConst.Empty;
        private string m_Category = ShareConst.Empty;
        private string m_Keywords = ShareConst.Empty;
        private string m_Desc = ShareConst.Empty;
        private string m_HyperlinkBase = ShareConst.Empty;
        private string m_AlternateNames = ShareConst.Empty;
        private string m_Template = ShareConst.Empty;
        private string m_BuildNumberCreated = ShareConst.Empty;
        private string m_BuildNumberEdited = ShareConst.Empty;
        private string m_Language = ShareConst.Empty;
        private byte[] m_PreviewPicture = null;
	    private CustomPropCollection m_CustomProps;


        private DateTime m_TimeCreated = ShareConst.DateDefault;
        private DateTime m_TimeSaved = ShareConst.DateDefault;
        private DateTime m_TimeEdited = ShareConst.DateDefault;
        private DateTime m_TimePrinted = ShareConst.DateDefault;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal DocumentProperties(Node parent)
		{
            m_Node = new DocumentPropertiesNode(this, parent);
            m_CustomProps = new CustomPropCollection(Node);

		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DocPropConst.DocumentProperties; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Title == ShareConst.Empty &&
                       m_Subject == ShareConst.Empty &&
                       m_Creator == ShareConst.Empty &&
                       m_Manager == ShareConst.Empty &&
                       m_Company == ShareConst.Empty &&
                       m_Category == ShareConst.Empty &&
                       m_Keywords == ShareConst.Empty &&
                       m_Desc == ShareConst.Empty &&
                       m_HyperlinkBase == ShareConst.Empty &&
                       m_AlternateNames == ShareConst.Empty &&
                       m_Template == ShareConst.Empty &&
                       m_BuildNumberCreated == ShareConst.Empty &&
                       m_BuildNumberEdited == ShareConst.Empty &&
                       m_PreviewPicture == null &&
                       m_CustomProps.IsDefault &&
                       m_TimeCreated == ShareConst.DateDefault &&
                       m_TimeSaved == ShareConst.DateDefault &&
                       m_TimeEdited == ShareConst.DateDefault &&
                       m_TimePrinted == ShareConst.DateDefault;
            }
        }
        /// <summary>
        /// Contains a user-defined text string that serves as a descriptive title for the document. Maximum length is 63 characters.
        /// </summary>
        public string Title
        {
            get { return m_Title; }
            set { m_Title = value; }
        }

        /// <summary>
        /// Contains a user-defined text string that describes the contents of the document. Maximum length is 63 characters.
        /// </summary>
        public string Subject
        {
            get { return m_Subject; }
            set { m_Subject = value; }
        }

        /// <summary>
        /// Identifies who created or last updated the file. The maximum length is 63 characters.
        /// </summary>
        public string Creator
        {
            get { return m_Creator; }
            set { m_Creator = value; }
        }

        /// <summary>
        /// Contains a user-entered text string identifying the person in charge of the project or department. The maximum length is 63 characters.
        /// </summary>
        public string Manager
        {
            get { return m_Manager; }
            set { m_Manager = value; }
        }

        /// <summary>
        /// Contains user-entered information identifying the company creating the drawing or the company the drawing is being created for. Maximum length is 63 characters.
        /// </summary>
        public string Company
        {
            get { return m_Company; }
            set { m_Company = value; }
        }

        /// <summary>
        /// Specifies the descriptive text for the type of drawing, such as flowchart or office layout. This text can also be entered in the Microsoft Visio user interface in the Category box in the Properties dialog box.
        /// </summary>
        public string Category
        {
            get { return m_Category; }
            set { m_Category = value; }
        }

        /// <summary>
        /// Contains a text string that identifies topics or other important information about the file, such as project name, client name, or version number. The maximum string length is 63 characters.
        /// </summary>
        public string Keywords
        {
            get { return m_Keywords; }
            set { m_Keywords = value; }
        }
        /// <summary>
        /// Specifies the language
        /// </summary>
        /// <example>
        /// <code> 
        /// [C#]
        /// 
        /// Language = "en-GB";
        /// Language = "en-US";
        /// </code></example>
        public string Language
        {
            get { return m_Language; }
            set
            { 
                m_Language = value;
                
            }
        }
        /// <summary>
        /// Contains a descriptive text string for a document. Use this element to store important information about the document, such as its purpose, recent changes, or pending changes. The maximum is 191 characters.
        /// </summary>
        public string Desc
        {
            get { return m_Desc; }
            set { m_Desc = value; }
        }

        /// <summary>
        /// Contains the path to be used for relative hyperlinks (hyperlinks for which the linked file location is described in relation to the Microsoft Visio diagram). By default, a hyperlink path is relative to the current document unless a different path is specified in this element. Maximum length is 256 characters.
        /// </summary>
        public string HyperlinkBase
        {
            get { return m_HyperlinkBase; }
            set { m_HyperlinkBase = value; }
        }

        /// <summary>
        /// Specifies the alternate names for a document.
        /// </summary>
        public string AlternateNames
        {
            get { return m_AlternateNames; }
            set { m_AlternateNames = value; }
        }

        /// <summary>
        /// Contains a string value specifying the file name of the template from which the document was created.
        /// </summary>
        public string Template
        {
            get { return m_Template; }
            set { m_Template = value; }
        }

        /// <summary>
        /// Contains the full build number of the instance used to create the document.
        /// </summary>
        public string BuildNumberCreated
        {
            get { return m_BuildNumberCreated; }
            set { m_BuildNumberCreated = value; }
        }
        /// <summary>
        /// Contains the build number of the instance last used to edit the document.
        /// </summary>
        public string BuildNumberEdited
        {
            get { return m_BuildNumberEdited; }
            set { m_BuildNumberEdited = value; }
        }

        /// <summary>
        /// Contains a metafile stream that serves as a preview of the document.
        /// </summary>
        public byte[] PreviewPicture
        {
            get { return m_PreviewPicture; }
            set { m_PreviewPicture = value; }
        }

        //Contains a collection of custom properties.
        //CustomProps

        /// <summary>
        /// Contains date and time value indicating when the document was created.
        /// </summary>
        public DateTime TimeCreated
        {
            get { return m_TimeCreated; }
            set { m_TimeCreated = value; }
        }

        /// <summary>
        /// Contains date and time value indicating when the document was last saved.
        /// </summary>
        public DateTime TimeSaved
        {
            get { return m_TimeSaved; }
            set { m_TimeSaved = value; }
        }

        /// <summary>
        /// Contains date and time value indicating when the document was last edited.
        /// </summary>
        public DateTime TimeEdited
        {
            get { return m_TimeEdited; }
            set { m_TimeEdited = value; }
        }

        /// <summary>
        /// Contains date and time value indicating when the document was last printed.
        /// </summary>
        public DateTime TimePrinted
        {
            get { return m_TimePrinted; }
            set { m_TimePrinted = value; }
        }

        /// <summary>
        /// Collection of CustomProp.
        /// </summary>
        public CustomPropCollection CustomProps
        {
            get { return m_CustomProps; }
        }



	    #endregion

        #region Internal Class

        internal class DocumentPropertiesNode : Node
        {
            #region Private fields
            private DocumentProperties m_obj;
            #endregion

            #region Public Constructors
            internal DocumentPropertiesNode(DocumentProperties obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DocumentPropertiesNode(DocumentProperties obj)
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
