using System;

namespace Aspose.Diagram
{
  
	/// <summary>
    /// Represents a single validation rule in a diagram validation rule set.
	/// </summary>
    public class Rule
	{
		#region Private fields

        private long m_Id = ShareConst.LongDefault;
        private string m_NameU = ShareConst.Empty;
        private string m_Category = ShareConst.Empty;
        private string m_Description = ShareConst.Empty;
        private VisRuleTargetsValue m_RuleTarget = VisRuleTargetsValue.Undefined;
	    private Node m_Node;
        private BOOL m_Ignored = ShareConst.BoolDefault;
        private RuleValue m_RuleFilter = new RuleValue(ShareConst.Empty, ShareConst.Empty);
        private RuleValue m_RuleTest = new RuleValue(ShareConst.Empty, ShareConst.Empty);
		#endregion

        #region Public Field
        /// <summary>
        /// Specifies the logical expression that determines whether the validation rule should be applied to a target object.
        /// </summary>
        public RuleValue RuleFilter 
        {
            get { return m_RuleFilter; }
            set { m_RuleFilter = value; }
        }
        /// <summary>
        /// Specifies the logical expression that determines whether the target object satisfies the validation rule
        /// </summary>
        public RuleValue RuleTest
        {
            get { return m_RuleTest; }
            set { m_RuleTest = value; }
        }
        #endregion

        #region Public Constructors
        internal Rule(Node parent)
		{
            m_Node = new RuleNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public Rule() : this(null)
        {
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return ValidationConst.Rule; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.LongDefault &&
                       m_NameU == ShareConst.Empty &&
                       m_Category == ShareConst.Empty &&
                       m_Description == ShareConst.Empty &&
                       m_RuleTarget == VisRuleTargetsValue.Undefined &&
                       m_Ignored == ShareConst.BoolDefault;
            }
        }
        /// <summary>
        /// Specifies the unique identifier of the validation rule.
        /// </summary>
	    public long ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// Specifies the universal name of the validation rule.
        /// </summary>
	    public string NameU
	    {
	        get { return m_NameU; }
	        set { m_NameU = value; }
	    }
        /// <summary>
        /// Specifies the text displayed in the Category column of the Issues window. Default is an empty string.
        /// </summary>
	    public string Category
	    {
	        get { return m_Category; }
	        set { m_Category = value; }
	    }
        /// <summary>
        /// the description of the validation rule that appears in the user interface. Default is "Unknown".
        /// </summary>
	    public string Description
	    {
	        get { return m_Description; }
	        set { m_Description = value; }
	    }
        /// <summary>
        /// Specifies the type of object to which the validation rule applies.
        /// </summary>
	    public VisRuleTargetsValue RuleTarget
	    {
	        get { return m_RuleTarget; }
	        set { m_RuleTarget = value; }
	    }
        /// <summary>
        /// Specifies whether the validation rule is currently ignored. Default is False.
        /// </summary>
        public BOOL Ignored
	    {
	        get { return m_Ignored; }
	        set { m_Ignored = value; }
	    }

	    #endregion

        #region Internal Class

        internal class RuleNode : Node
        {
            #region Private fields
            private Rule m_obj;
            #endregion

            #region Public Constructors
            internal RuleNode(Rule obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RuleNode(Rule obj)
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
