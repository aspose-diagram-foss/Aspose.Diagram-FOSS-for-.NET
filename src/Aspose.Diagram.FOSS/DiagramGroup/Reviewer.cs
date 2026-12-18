using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that contain identifying information about a document reviewer.
	/// </summary>
	public class Reviewer
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private Str2Value m_Name = new Str2Value(ShareConst.Empty);
		private Str2Value m_Initials = new Str2Value(ShareConst.Empty);
		private ColorValue m_Color = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
		private IntValue m_ReviewerID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private IntValue m_CurrentIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public Reviewer() : this(null)
		{
		}

        internal Reviewer(Node parent)
        {
            m_Node = new ReviewerNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ReviewerConst.Reviewer; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_Name.IsDefault &&
                       m_Initials.IsDefault &&
                       m_Color.IsDefault &&
                       m_ReviewerID.IsDefault &&
                       m_CurrentIndex.IsDefault;

            }
        }



        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
	    ///Name element specifies the name of a document reviewer.
	    /// </summary>
	    public Str2Value Name
	    {
	        get { return m_Name; }
	    }

	    /// <summary>
	    ///Contains the initials of a document reviewer.
	    /// </summary>
	    public Str2Value Initials
	    {
	        get { return m_Initials; }
	    }

	    /// <summary>
	    ///Color element specifies an RGB value representing the color assigned to a document reviewer's markup.
	    /// </summary>
	    public ColorValue Color
	    {
	        get { return m_Color; }
	    }

	    /// <summary>
	    ///Contains the ID number of the reviewer adding markup to the document.
	    /// </summary>
	    public IntValue ReviewerID
	    {
	        get { return m_ReviewerID; }
	    }

	    /// <summary>
	    ///Indicates the value of the MarkerIndex element that will be added when the current reviewer adds another comment to the document.
	    /// </summary>
	    public IntValue CurrentIndex
	    {
	        get { return m_CurrentIndex; }
	    }

	    #endregion
        #region Internal Class

        internal class ReviewerNode : Node
        {
            #region Private fields
            private Reviewer m_obj;
            #endregion

            #region Public Constructors
            internal ReviewerNode(Reviewer obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ReviewerNode(Reviewer obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
            }
            #endregion
        }
        #endregion
	}
}
