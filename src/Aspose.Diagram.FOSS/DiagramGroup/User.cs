using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains a work area for entering formulas in user-specific elements that are referred to by other elements and add-on tools.
	/// </summary>
	public class User : ICloneable
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private Node m_Node;
        private Value m_Value;	    
		private Str2Value m_Prompt = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public User() : this(null)
        {
        }
        internal User(Node parent)
        {
            m_Node = new UserNode(this, parent);
            m_Value = new Value(DGConst.Value, m_Node);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.UserConst.User; }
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
                       Value.IsDefault &&
                       m_Prompt.IsDefault;
            }
        }

	    /// <summary>
	    ///Contains solution-specific, well-formed XML data that is prefixed in an explicit namespace and is stored with a document.
	    /// </summary>
	    public Value Value
	    {
	        get { return m_Value; }
            set { m_Value = value; }
	    }

        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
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
	    ///It specifies a descriptive prompt or comment for the user-defined element.
	    /// </summary>
	    public Str2Value Prompt
	    {
	        get { return m_Prompt; }
            set { m_Prompt = value; }
	    }

        #endregion
        
        #region Internal Class

        internal class UserNode : Node
        {
            #region Private fields
            private User m_obj;
            #endregion

            #region Public Constructors
            internal UserNode(User obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal UserNode(User obj)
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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
