namespace Aspose.Diagram
{
	/// <summary>
	/// Rule collection.
	/// </summary>
	public class RuleCollection : Collection<Rule>
	{

        #region Private Methods
        private Node m_parent;
        #endregion

		#region Public Constructors 
        internal RuleCollection(Node parent)
		{
		    m_parent = parent;
		}
		#endregion

		#region Public properties
		#endregion

		#region Public methods
		/// <summary>
		/// Add the rule in the collection.
		/// </summary>
		/// <param name="rule"></param>
		/// <returns></returns>
		public new int Add(Rule rule)
		{
		    rule.Node.Parent = m_parent;
            this.InnerList.Add(rule);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
		/// Remove the rule from the collection.
		/// </summary>
		/// <param name="rule"></param>
		public void Remove(Rule rule)
		{
            InnerList.Remove(rule);
		}

       
		#endregion

	}
}
