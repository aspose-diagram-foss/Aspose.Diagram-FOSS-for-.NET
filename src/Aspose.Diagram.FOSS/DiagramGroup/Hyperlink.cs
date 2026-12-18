using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements for creating multiple jumps between a shape or drawing page and another drawing page, another file, or a Web site.
	/// </summary>
	public class Hyperlink
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private Node m_Node;

        private Str2Value m_Description = new Str2Value(ShareConst.Empty);
		private Str2Value m_Address = new Str2Value(ShareConst.Empty);
		private Str2Value m_SubAddress = new Str2Value(ShareConst.Empty);
		private Str2Value m_ExtraInfo = new Str2Value(ShareConst.Empty);
		private Str2Value m_Frame = new Str2Value(ShareConst.Empty);
		private BoolValue m_NewWindow = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_Default = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Invisible = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_SortKey = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Hyperlink() : this(null)
        {

        }
        internal Hyperlink(Node parent)
        {
            m_Node = new HyperlinkNode(this, parent);
            //for visio 2013 Diagramnet50170
            this.ID = 1;
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.HyperlinkConst.Hyperlink; }
        }


        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_ID == ShareConst.IntDefault &&
                       m_Description.IsDefault &&
                       m_Address.IsDefault &&
                       m_SubAddress.IsDefault &&
                       m_ExtraInfo.IsDefault &&
                       m_Frame.IsDefault &&
                       m_NewWindow.IsDefault &&
                       m_Default.IsDefault &&
                       m_Invisible.IsDefault &&
                       m_SortKey.IsDefault;
            }
        }

        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value.Replace(" ",""); }
        }
        /// <summary>
        ///  The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }

        /// <summary>
        ///  The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///Description element contains a text string that describes the hyperlink.
	    /// </summary>
	    public Str2Value Description
	    {
	        get { return m_Description; }
	    }

	    /// <summary>
	    ///Specifies a URL address, DOS file name, or UNC path to jump to.
	    /// </summary>
	    public Str2Value Address
	    {
	        get { return m_Address; }
	    }

	    /// <summary>
	    ///Specifies a location within the target document to link to.
	    /// </summary>
	    public Str2Value SubAddress
	    {
	        get { return m_SubAddress; }
	    }

	    /// <summary>
	    ///Contains information to be used in resolving a URL, such as the coordinates of an image map. For example, x=41 y=7 would specify the coordinates of an image map.
	    /// </summary>
	    public Str2Value ExtraInfo
	    {
	        get { return m_ExtraInfo; }
	    }

	    /// <summary>
	    ///Contains the name of a frame to target when Microsoft Visio is open as an active document in a container application. The default is an empty string.
	    /// </summary>
	    public Str2Value Frame
	    {
	        get { return m_Frame; }
	    }

	    /// <summary>
	    ///Specifies whether Microsoft Visio opens a window in a new location when it follows a hyperlink to open a Web page or another Visio document.
	    /// </summary>
	    public BoolValue NewWindow
	    {
	        get { return m_NewWindow; }
	    }

	    /// <summary>
	    ///Specifies the default hyperlink for a shape or page.
	    /// </summary>
        public BoolValue Default
	    {
	        get { return m_Default; }
	    }

	    /// <summary>
	    ///Invisible element indicates whether a hyperlink appears on the shortcut menu for a shape or page.
	    /// </summary>
	    public BoolValue Invisible
	    {
	        get { return m_Invisible; }
	    }

	    /// <summary>
	    ///Invisible element indicates whether a hyperlink appears on the shortcut menu for a shape or page.
	    /// </summary>
	    public Str2Value SortKey
	    {
	        get { return m_SortKey; }
	    }

        #endregion
        
        #region Internal Class

        internal class HyperlinkNode : Node
        {
            #region Private fields
            private Hyperlink m_obj;
            #endregion

            #region Public Constructors
            internal HyperlinkNode(Hyperlink obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal HyperlinkNode(Hyperlink obj)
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

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
            }
            #endregion
        }
        #endregion


        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Hyperlink copy = new Hyperlink(Node);
            copy.m_Description = new Str2Value(ShareConst.Empty);
            copy.m_Description = (Str2Value)this.m_Description.Clone();
		    copy.m_Address = new Str2Value(ShareConst.Empty);
            copy.m_Address = (Str2Value)this.m_Address.Clone();
		    copy.m_SubAddress = new Str2Value(ShareConst.Empty);
            copy.m_SubAddress = (Str2Value)this.m_SubAddress.Clone();
		    copy.m_ExtraInfo = new Str2Value(ShareConst.Empty);
            copy.m_ExtraInfo = (Str2Value)this.m_ExtraInfo.Clone();
		    copy.m_Frame = new Str2Value(ShareConst.Empty);
            copy.m_Frame = (Str2Value)this.m_Frame.Clone();
		    copy.m_NewWindow = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_NewWindow = (BoolValue)this.m_NewWindow.Clone();
            copy.m_Default = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_Default = (BoolValue)this.m_Default.Clone();
		    copy.m_Invisible = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
            copy.m_Invisible = (BoolValue)this.m_Invisible.Clone();
            copy.m_SortKey = new Str2Value(ShareConst.Empty);
            copy.m_SortKey = (Str2Value)this.m_SortKey.Clone();
            copy.Name = this.Name;
            copy.NameU = this.NameU;
            copy.ID = this.ID;
            copy.Del = this.Del;
            return copy;

        }

        #endregion

	}
}
