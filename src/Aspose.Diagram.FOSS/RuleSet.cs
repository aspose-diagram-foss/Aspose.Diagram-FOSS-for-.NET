using System;

namespace Aspose.Diagram
{
	/// <summary>
    /// Represents one set of diagram validation rules.
	/// </summary>
    public class RuleSet
	{
		#region Private fields

        private long m_Id = ShareConst.LongDefault;
        private string m_NameU = ShareConst.Empty;
        private string m_Name = ShareConst.Empty;
        private string m_Description = ShareConst.Empty;
        private BOOL m_Enabled = ShareConst.BoolDefault;

        private BOOL m_RuleSetFlags = ShareConst.BoolDefault;
	    private RuleCollection m_Rules;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal RuleSet(Node parent)
		{
            m_Rules = new RuleCollection(Node);
            m_Node = new RuleSetNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public RuleSet() : this(null)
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
            get { return ValidationConst.RuleSet; }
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
                       m_Name == ShareConst.Empty &&
                       m_Description == ShareConst.Empty &&
                       m_Enabled == ShareConst.BoolDefault &&
                       m_RuleSetFlags == ShareConst.BoolDefault &&
                       m_Rules.IsDefault;
            }
        }
        /// <summary>
        /// Specifies the unique identifier of the validation rule set.
        /// </summary>
	    public long ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// Specifies the universal name of the validation rule set.
        /// </summary>
	    public string NameU
	    {
	        get { return m_NameU; }
	        set { m_NameU = value; }
	    }
        /// <summary>
        /// Specifies the local name of the validation rule set. Defaults to NameU attribute value.
        /// </summary>
	    public string Name
	    {
	        get { return m_Name; }
	        set { m_Name = value; }
	    }
        /// <summary>
        /// Specifies the description of the validation rule set that appears in the user interface. Default is an empty string.
        /// </summary>
	    public string Description
	    {
	        get { return m_Description; }
	        set { m_Description = value; }
	    }
        /// <summary>
        /// Specifies whether the rules in the specified validation rule set are checked when validation is triggered for the current document. Default is True.
        /// </summary>
        public BOOL Enabled
	    {
	        get { return m_Enabled; }
	        set { m_Enabled = value; }
	    }
        /// <summary>
        /// Specifies whether the rule set appears in the Rules to Check list.
        /// </summary>
        public BOOL RuleSetFlags
	    {
	        get { return m_RuleSetFlags; }
	        set { m_RuleSetFlags = value; }
	    }
        /// <summary>
        /// Rule collection.
        /// </summary>
	    public RuleCollection Rules
	    {
	        get { return m_Rules; }
	    }

	    #endregion

        #region Internal Class

        internal class RuleSetNode : Node
        {
            #region Private fields
            private RuleSet m_obj;
            #endregion

            #region Public Constructors
            internal RuleSetNode(RuleSet obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RuleSetNode(RuleSet obj)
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
