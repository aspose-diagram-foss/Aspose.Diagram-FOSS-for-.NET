using System;


namespace Aspose.Diagram
{
  
	/// <summary>
    /// Contains elements that control the document's preview quality, scope, and output format.
	/// </summary>
    public class DocProps : ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private OutputFormat m_OutputFormat = new OutputFormat(OutputFormatValue.Undefined);
        private BoolValue m_LockPreview = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_AddMarkup = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_ViewMarkup = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_PreviewQuality = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private PreviewScope m_PreviewScope = new PreviewScope(PreviewScopeValue.Undefined);
        private IntValue m_DocLangID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal DocProps(Node parent)
		{
            m_Node = new DocPropsNode(this, parent);
		}
		#endregion

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.DocPropsConst.DocProps; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_OutputFormat.IsDefault &&
                       m_LockPreview.IsDefault &&
                       m_AddMarkup.IsDefault &&
                       m_ViewMarkup.IsDefault &&
                       m_PreviewQuality.IsDefault &&
                       m_PreviewScope.IsDefault &&
                       m_DocLangID.IsDefault;
            }
        }

		#region Public properties

        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    /// Specifies the output format for a drawing.
	    /// </summary>
	    public OutputFormat OutputFormat
	    {
	        get { return m_OutputFormat; }
	    }

	    /// <summary>
	    /// Specifies whether a preview is saved each time you save a drawing.
	    /// </summary>
	    public BoolValue LockPreview
	    {
	        get { return m_LockPreview; }
	    }

	    /// <summary>
	    /// Indicates whether the document is being reviewed for markup.
	    /// </summary>
	    public BoolValue AddMarkup
	    {
	        get { return m_AddMarkup; }
	    }

	    /// <summary>
	    /// Determines whether markup appears in the drawing window.
	    /// </summary>
	    public BoolValue ViewMarkup
	    {
	        get { return m_ViewMarkup; }
	    }

	    /// <summary>
	    /// Specifies whether the drawing preview is draft quality or detailed.
	    /// </summary>
	    public BoolValue PreviewQuality
	    {
	        get { return m_PreviewQuality; }
	    }

	    /// <summary>
	    /// Specifies whether the document includes a preview, and, if so, whether the preview shows only the first page or all the pages in the document.
	    /// </summary>
	    public PreviewScope PreviewScope
	    {
	        get { return m_PreviewScope; }
	    }

	    /// <summary>
	    /// Indicates the default language for the document.
	    /// </summary>
	    public IntValue DocLangID
	    {
	        get { return m_DocLangID; }
	    }

	    #endregion

        #region Internal Class

        internal class DocPropsNode : Node
        {
            #region Private fields
            private DocProps m_obj;
            #endregion

            #region Public Constructors
            internal DocPropsNode(DocProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DocPropsNode(DocProps obj)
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
		#region ICloneable Members
		/// <summary>
		/// Creates deep copy of this instance.
		/// </summary>
		/// <returns></returns>
		public object Clone()
		{
			DocProps copy = new DocProps(Node);
			copy.m_Del = this.m_Del;
			copy.m_OutputFormat = (OutputFormat)this.m_OutputFormat.Clone();
			copy.m_LockPreview = (BoolValue)this.m_LockPreview.Clone();
			copy.m_AddMarkup = (BoolValue)this.m_AddMarkup.Clone();
			copy.m_ViewMarkup = (BoolValue)this.m_ViewMarkup.Clone();
			copy.m_PreviewQuality = (BoolValue)this.m_PreviewQuality.Clone();
			copy.m_PreviewScope = (PreviewScope)this.m_PreviewScope.Clone();
			copy.m_DocLangID = (IntValue)this.m_DocLangID.Clone();
			return copy;
		}

		#endregion
	}
}
