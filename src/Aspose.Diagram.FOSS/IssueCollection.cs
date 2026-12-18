namespace Aspose.Diagram
{
	/// <summary>
	/// Issue collection.
	/// </summary>
	public class IssueCollection : Collection<Issue>
	{

        #region Private Methods
        private Node m_Node;
        #endregion

		#region Public Constructors 
        internal IssueCollection(Node parent)
		{
            m_Node = new IssueCollectionNode(this, parent);
		}



	    #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return ValidationConst.Issues; }
        }

		#endregion

		#region Public methods
		/// <summary>
		/// Add the issue in the collection.
		/// </summary>
		/// <param name="issue"></param>
		/// <returns></returns>
		public new int Add(Issue issue)
		{
		    issue.Node.Parent = Node;
            this.InnerList.Add(issue);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the issue from the collection.
		/// </summary>
		/// <param name="issue"></param>
		public void Remove(Issue issue)
		{
            InnerList.Remove(issue);
		}

       
		#endregion

        #region Internal Class

        internal class IssueCollectionNode : Node
        {
            #region Private fields
            private IssueCollection m_obj;
            #endregion

            #region Public Constructors
            internal IssueCollectionNode(IssueCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal IssueCollectionNode(IssueCollection obj)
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
