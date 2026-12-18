using System;


namespace Aspose.Diagram
{
	/// <summary>
    /// Represents a single validation issue in the document.
	/// </summary>
    public class Issue
	{
		#region Private fields

        private long m_Id = ShareConst.LongDefault;
        private BOOL m_Ignored = ShareConst.BoolDefault;
        private IssueTarget m_IssueTarget = new IssueTarget(0, 0);
        private RuleInfo m_RuleInfo = new RuleInfo(0,0);
        private Node m_Node;
        #endregion

        #region Public Constructors
        internal Issue(Node parent)
		{
            m_Node = new IssueNode(this, parent);
		}
        /// <summary>
        /// Constructor
        /// </summary>
        public Issue()
        {
            m_Node = new Node(ValidationConst.Issue);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return ValidationConst.Issue; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.LongDefault &&
                       m_Ignored == ShareConst.BoolDefault &&
                       m_IssueTarget.IsDefault &&
                       m_RuleInfo.IsDefault;
            }
        }

        /// <summary>
        /// Specifies the unique identifier of the validation issue.
        /// </summary>
	    public long ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// Specifies whether the validation issue is currently ignored. The default is False.
        /// </summary>
        public BOOL Ignored
	    {
	        get { return m_Ignored; }
	        set { m_Ignored = value; }
	    }

	    /// <summary>
	    /// Depending on the target of the parent validation issue, specifies either the page, or both the page and the shape, that the parent validation issue is associated with. If the target of the parent validation issue is a document, IssueTarget specifies neither a page nor a shape.
	    /// </summary>
	    public IssueTarget IssueTarget
	    {
	        get { return m_IssueTarget; }
	    }

	    /// <summary>
	    /// Specifies information about the validation rule that the parent validation issue pertains to.
	    /// </summary>
	    public RuleInfo RuleInfo
	    {
	        get { return m_RuleInfo; }
	    }

	    #endregion

        #region Internal Class

        internal class IssueNode : Node
        {
            #region Private fields
            private Issue m_obj;
            #endregion

            #region Public Constructors
            internal IssueNode(Issue obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal IssueNode(Issue obj)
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

    }
}
