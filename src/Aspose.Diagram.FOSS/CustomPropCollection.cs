namespace Aspose.Diagram
{
	/// <summary>
    /// CustomProps collection.
	/// </summary>
	public class CustomPropCollection : Collection<CustomProp>
	{
		#region Private fields

	    private Node m_Node;
		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public CustomPropCollection() : this(null)
		{
		}

        internal CustomPropCollection(Node parent)
        {
            m_Node = new CustomPropCollectionNode(this, parent);
        }


	    #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DocPropConst.CustomProps; }
        }

        /// <summary>
        /// Add the CustomProp object in the collection.
        /// </summary>
        /// <param name="customProp"></param>
        /// <returns></returns>
        public new int Add(CustomProp customProp)
        {
            //add parent
            this.InnerList.Add(customProp);
            int index = this.InnerList.Count - 1;
            return index;
        }

        /// <summary>
        /// Remove the CustomProp object from the collection.
        /// </summary>
        /// <param name="customProp"></param>
        public void Remove(CustomProp customProp)
        {
            this.InnerList.Remove(customProp);
        }
        
		#endregion

        #region Internal Class

        internal class CustomPropCollectionNode : Node
        {
            #region Private fields
            private CustomPropCollection m_obj;
            #endregion

            #region Public Constructors
            internal CustomPropCollectionNode(CustomPropCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal CustomPropCollectionNode(CustomPropCollection obj)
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
