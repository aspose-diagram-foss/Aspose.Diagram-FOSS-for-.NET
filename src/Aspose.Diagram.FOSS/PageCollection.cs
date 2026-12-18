using System;
using System.Collections;
using System.Collections.Generic;
namespace Aspose.Diagram
{
	/// <summary>
	/// Page collection.
	/// </summary>
    public class PageCollection : Collection<Page>, IDisposable
	{

        #region Private Methods
        private Node m_Node;
        #endregion

		#region Public Constructors 
        internal PageCollection(Node parent)
		{
            Node = new PageCollectionNode(this, parent);
		}


	    #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
            set { m_Node = value; }
        }

        internal string NodeName
        {
            get { return DiagramConst.Pages; }
        }

		#endregion

		#region Public methods
		/// <summary>
		/// Add the page in the collection.
		/// </summary>
		/// <param name="page"></param>
		/// <returns></returns>
		public new int Add(Page page)
		{
		    page.Node.Parent = Node;
            Page p = GetPage(page.ID);
            if (page.ID < 0 || p != null)
            {
                page.ID = this.GetMaxId() + 1;
            }
            page.SetInternalDiagram( this.GetDiagram());
            this.InnerList.Add(page);
            int index = this.InnerList.Count - 1;
            return index;

        }
        internal Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent;
            return (Diagram)diagramNode.Obj;
        }
        /// <summary>
        /// Is used for unit test to add in collection Mock object of Page.
        /// </summary>
        internal int Add(IPage page)
        {
            Page concretePage = page as Page;
            this.InnerList.Add(concretePage);
            int index = this.InnerList.Count - 1;
            return index;
    
        }

        /// <summary>
        /// Gets the max ID.
        /// </summary>
        /// <returns></returns>
        internal int GetMaxId()
        {
            if (this.InnerList.Count == 0)
                return 0;
            int max = ((Page)this.InnerList[0]).ID;
            foreach (Page page in this.InnerList)
            {
                if (page.ID > max )
                    max = page.ID;
            }
            return max;
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                Page page = (Page)this[i];
                this.RemoveAt(i);
                page.Dispose();
            }
            GC.SuppressFinalize(this);
        }

		/// <summary>
		/// Remove the page from the collection.
		/// </summary>
		/// <param name="page"></param>
		public void Remove(Page page)
		{
            InnerList.Remove(page);
		}


        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Page GetPage(int ID)
        {
            
            Page ret = null;
            if (ID != ShareConst.IntDefault_)
            {
                foreach (Page master in InnerList)
                {
                    if (master.ID == ID)
                    {
                        ret = master;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Gets the element at the specified name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Page GetPage(string name)
        {
  
            if (name == null || name.Length == 0)
                return null;
            Page ret = null;

            foreach (Page page in InnerList)
            {
                if ((page.Name != null && page.Name == name))
                {
                    return page;
                }
            }
            foreach (Page page in InnerList)
            {
                if (page.NameU!= null && page.NameU == name)
                {
                    return page;
                }
            }

            return ret;
        }

        /// <summary>
        /// Gets backpage from ID.
        /// </summary>
        internal Page GetBackPage(int id)
        {
            if (this.InnerList.Count == 0)
                return null;
            foreach (Page page in this.InnerList)
            {
                if (page.BackPageID == id)
                    return page;
            }
            return null;
        }

        
        internal bool haveComments()
        {
            foreach (Page page in InnerList)
            {
                if (page.PageSheet.Annotations.Count >0)
                {
                    return true;
                }
            }
            return false;
        }

        internal void SortBackground()
        {
            ArrayList backPages = new ArrayList();
            foreach (Page page in InnerList)
            {
                if (page.Background == BOOL.True)
                {
                    backPages.Add(page);
                }
            }
            foreach (Page page in backPages)
            {
                InnerList.Remove(page);
            }
            backPages.Sort(new ComparerPage());
            foreach (Page page in backPages)
            {
                InnerList.Add(page);
            }
        }

		#endregion



        internal class PageCollectionNode : Node
        {
            #region Private fields
            private PageCollection m_obj;
            #endregion

            #region Public Constructors
            internal PageCollectionNode(PageCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PageCollectionNode(PageCollection obj)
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
        internal class ComparerPage : IComparer<Page>, IComparer
        {

            #region IComparer Members

            public int Compare(Page obj1, Page obj2)
            {
                int ret = 0;
                Page page1 = obj1 as Page;
                Page page2 = obj2 as Page;
                if (page1 != null && page2 != null)
                {
                    ret = page1.ID.CompareTo(page2.ID);
                }
                return ret;
            }

            public int Compare(object obj1, object obj2)
            {
                int ret = 0;
                Page page1 = obj1 as Page;
                Page page2 = obj2 as Page;
                if (page1 != null && page2 != null)
                {
                    ret = page1.ID.CompareTo(page2.ID);
                }
                return ret;
            }

            #endregion
        }

       
    }
}
