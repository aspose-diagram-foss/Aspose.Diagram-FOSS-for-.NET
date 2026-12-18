namespace Aspose.Diagram
{
	/// <summary>
	/// SolutionXML collection.
	/// </summary>
	public class SolutionXMLCollection : Collection<SolutionXML>
	{
        private Node m_Node;
		#region Public Constructors 
        internal SolutionXMLCollection(Node parent)
		{
            Node = new SolutionXMLCollectionNode(this, parent);
		}
		#endregion

		#region Public properties



	    #endregion

		#region Public methods
        internal Node Node
        {
            get { return m_Node; }
            set { m_Node = value; }
        }

        internal string NodeName
        {
            get { return DGConst.Solutions; }
        }

		/// <summary>
        /// Add the SolutionXML in the collection.
		/// </summary>
        /// <param name="solutionXml"></param>
		/// <returns></returns>
        public new int Add(SolutionXML solutionXml)
		{
            this.InnerList.Add(solutionXml);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the SolutionXML from the collection.
		/// </summary>
        /// <param name="solutionXml"></param>
        public void Remove(SolutionXML solutionXml)
		{
            InnerList.Remove(solutionXml);
		}


        /// <summary>
        /// Gets the element at the specified attribute Name. Returns null if an element is not exist.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public SolutionXML this[string name]
        {
            get
            {
                SolutionXML ret = null;
                foreach (SolutionXML solutionXml in InnerList)
                {
                    if (solutionXml.Name == name)
                        ret = solutionXml;
                }
                return ret;
            }
        }
		#endregion

        internal class SolutionXMLCollectionNode : Node
        {
            #region Private fields
            private SolutionXMLCollection m_obj;
            #endregion

            #region Public Constructors
            internal SolutionXMLCollectionNode(SolutionXMLCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal SolutionXMLCollectionNode(SolutionXMLCollection obj)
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
	}
}
