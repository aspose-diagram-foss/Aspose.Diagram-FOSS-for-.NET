namespace Aspose.Diagram
{
	/// <summary>
    /// Stores information about diagram validation for the document.
	/// </summary>
    public class Validation
	{
		#region Private fields

	    private ValidationProperties m_ValidationProperties = new ValidationProperties(ShareConst.DateDefault, ShareConst.BoolDefault);
	    private RuleSetCollection m_RuleSets;
	    private IssueCollection m_Issues;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal Validation(Node parent)
		{
            m_Node = new ValidationNode(this, parent);
            m_RuleSets = new RuleSetCollection(Node);
            m_Issues = new IssueCollection(Node);          
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.Validation; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ValidationProperties.IsDefault &&
                       m_RuleSets.IsDefault &&
                       m_Issues.IsDefault;
            }
        }
        /// <summary>
        /// Includes a RuleSet element for each validation rule set in the document.
        /// </summary>
	    public RuleSetCollection RuleSets
	    {
	        get { return m_RuleSets; }
	    }
        /// <summary>
        /// Contains all the Issue elements for the document.
        /// </summary>
	    public IssueCollection Issues
	    {
	        get { return m_Issues; }
	    }
        /// <summary>
        /// Encapsulates properties related to validation for the document.
        /// </summary>
	    public ValidationProperties ValidationProperties
	    {
	        get { return m_ValidationProperties; }
	    }

	    #endregion

        #region Internal Class

        internal class ValidationNode : Node
        {
            #region Private fields
            private Validation m_obj;
            #endregion

            #region Public Constructors
            internal ValidationNode(Validation obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ValidationNode(Validation obj)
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
