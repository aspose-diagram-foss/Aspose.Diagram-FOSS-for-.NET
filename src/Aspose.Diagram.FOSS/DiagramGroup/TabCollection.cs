using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Contains a collection of Tab elements
	/// </summary>
    public class TabCollection : Collection<Tab>
	{
		#region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
	    private Node m_Node;
        private int m_CharCount = 0;
		#endregion

		#region Public Constructors 
        internal TabCollection(Node parent)
        {
            m_Node = new TabCollectionNode(this, parent);
        }
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.TabsConst.Tabs; }
        }
		#endregion

		#region Public methods
		/// <summary>
        /// Add the Tab object in the collection.
		/// </summary>
		/// <param name="item"></param>
		/// <returns></returns>
		public new int Add(Tab item)
		{
		    item.Node.Parent = Node;
            this.InnerList.Add(item);
            int index = this.InnerList.Count - 1;
            return index;
        }

		/// <summary>
        /// Remove the Tab object from the collection.
		/// </summary>
		/// <param name="item"></param>
        public void Remove(Tab item)
		{
            InnerList.Remove(item);
		}

        

        /// <summary>
        /// Gets the element at the specified index IX
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Tab GetTab(int IX)
        {
            Tab ret = null;
            if (IsExist(IX))
                ret = this[IX];
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified IX.
        /// </summary>
        /// <param name="IX"></param>
        /// <returns></returns>
        internal Tab GetTabByIX(int IX)
        {
            Tab ret = null;
            foreach (Tab itemTab in InnerList)
            {
                if (itemTab.IX == IX)
                {
                    ret = itemTab;
                    break;
                }
            }
            return ret;
        }

        internal int CharCount
        {
            get { return m_CharCount; }
            set { m_CharCount = value; }
        }
		#endregion

		#region Protected properties
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        internal override bool IsDefault
        {
            get
            {
                return base.IsDefault && 
                       m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault;
            }
        }

	    #endregion

        #region Internal Class

        internal class TabCollectionNode : Node
        {
            #region Private fields
            private TabCollection m_obj;
            #endregion

            #region Public Constructors
            internal TabCollectionNode(TabCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TabCollectionNode(TabCollection obj)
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
