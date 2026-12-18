namespace Aspose.Diagram
{
	/// <summary>
	/// RuleSet collection.
	/// </summary>
	public class RuleSetCollection : Collection<RuleSet>
	{
        #region Private Methods
        private Node m_Node;
        #endregion

		#region Public Constructors 
        internal RuleSetCollection(Node parent)
		{
            m_Node = new RuleSetCollectionNode(this, parent);
		}

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return ValidationConst.RuleSets; }
        }

	    #endregion

		#region Public properties


		#endregion

		#region Public methods
		/// <summary>
		/// Add the ruleSet in the collection.
		/// </summary>
		/// <param name="ruleSet"></param>
		/// <returns></returns>
		public new int Add(RuleSet ruleSet)
		{
		    ruleSet.Node.Parent = Node;
            this.InnerList.Add(ruleSet);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the ruleSet from the collection.
		/// </summary>
		/// <param name="ruleSet"></param>
		public void Remove(RuleSet ruleSet)
		{
            InnerList.Remove(ruleSet);
		}

       
		#endregion

        #region Internal Class

        internal class RuleSetCollectionNode : Node
        {
            #region Private fields
            private RuleSetCollection m_obj;
            #endregion

            #region Public Constructors
            internal RuleSetCollectionNode(RuleSetCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RuleSetCollectionNode(RuleSetCollection obj)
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
