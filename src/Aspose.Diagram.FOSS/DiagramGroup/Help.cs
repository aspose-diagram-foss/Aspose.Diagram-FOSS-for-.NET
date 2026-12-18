namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements specifying the Shape element's Help file topic and copyright information.
	/// </summary>
    public class Help
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private Str2Value m_HelpTopic = new Str2Value(ShareConst.Empty);
        private Str2Value m_Copyright = new Str2Value(ShareConst.Empty);
		#endregion

		#region Public Constructors 
        internal Help(Node parent)
        {
            m_Node = new HelpNode(this, parent);
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.HelpConst.Help; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_HelpTopic.IsDefault &&
                       m_Copyright.IsDefault;

            }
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
	    /// Specifies the Shape element's Help topic ID.
	    /// </summary>
	    public Str2Value HelpTopic
	    {
	        get { return m_HelpTopic; }
	    }

	    /// <summary>
	    /// Contains a string representing a human-readable copyright statement.
	    /// </summary>
	    public Str2Value Copyright
	    {
	        get { return m_Copyright; }
	    }

        #endregion

        #region Internal Class

        internal class HelpNode : Node
        {
            #region Private fields
            private Help m_obj;
            #endregion

            #region Public Constructors
            internal HelpNode(Help obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal HelpNode(Help obj)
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
