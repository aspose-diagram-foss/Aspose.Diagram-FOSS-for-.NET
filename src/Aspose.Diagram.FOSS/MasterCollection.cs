using System;
using Aspose.Diagram.Pal;


namespace Aspose.Diagram
{
	/// <summary>
	/// Master collection. 
	/// </summary>
    public class MasterCollection : Collection<Master>
	{
		#region Private fields
        private Node m_Node;
	    private MasterShortcutCollection m_MasterShortcuts;
		#endregion

		#region Public Constructors 
        internal MasterCollection(Node parent)
		{
            m_Node = new MasterCollectionNode(this, parent);
            m_MasterShortcuts = new MasterShortcutCollection(Node);
		}
		#endregion

		#region Public properties

        /// <summary>
        /// MasterShortcut collection.
        /// </summary>
	    public MasterShortcutCollection MasterShortcuts
	    {
	        get { return m_MasterShortcuts; }
	    }

	    internal Node Node
	    {
	        get { return m_Node; }
	    }

        internal string NodeName
        {
            get { return DiagramConst.Masters; }
        }

	    #endregion

		#region Public methods
		/// <summary>
		/// Add the Master object in the collection.
		/// </summary>
		/// <param name="master"></param>
		/// <returns></returns>
		public new int Add(Master master)
		{

		    Aspose.Diagram.Manipulation.MastersHelper.AddStyleIfNeed(this.GetDiagram(),master);
		    master.Node.Parent = Node;
            if (master.RelId == null || master.RelId.Length == 0 || this.IsExistRelId(master.RelId))
            {
                master.RelId = "rId" + (GetDiagram().Masters.Count + 1);
            }

            if (GetMaster(master.ID) != null)
            {
                master.ID = (GetDiagram().Masters.Count + 3);
            }
            this.InnerList.Add(master);
            int id = master.ID;

            return id;
        }
        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or
        /// resetting unmanaged resources.
        /// </summary>
        internal void Dispose()
        {
            for (int i = Count - 1; i >= 0; i--)
            {
                Master master = (Master)this[i];
                this.RemoveAt(i);
                master.Dispose();
            }
            GC.SuppressFinalize(this);
        }


		/// <summary>
		/// Remove the Master object from the collection.
		/// </summary>
		/// <param name="master"></param>
		public void Remove(Master master)
		{

            InnerList.Remove(master);
		}

        

        /// <summary>
        /// Gets the element at the specified ID.
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public Master GetMaster(int ID)
        {
            Master ret = null;
            if (ID != ShareConst.IntDefault_)
            {
                foreach (Master master in InnerList)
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
		#endregion

        /// <summary>
        /// Get master by name.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Master GetMasterByName(string name)
        {
            Master ret = null;
            if (name != null && name != ShareConst.Empty)
            {
                foreach (Master master in InnerList)
                {
                    if ((master.Name == name)
                        ||(master.NameU == name))
                    {
                        ret = master;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Get master by name ignore case.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        internal Master GetMasterByNameIngoreCase(string name)
        {
            Master ret = null;
            if (name != null && name != ShareConst.Empty)
            {
                foreach (Master master in InnerList)
                {
                    if ((master.Name.ToLower() == name.ToLower())
                        || (master.NameU.ToLower() == name.ToLower()))
                    {
                        ret = master;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Get master by name.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        internal Master GetMasterByUniqueID(string id)
        {
            Master ret = null;
            if (id != null && id != ShareConst.Empty)
            {
                foreach (Master master in InnerList)
                {
                    if (master.UniqueID.ToString().ToUpper() == id)
                    {
                        ret = master;
                        break;
                    }
                }
            }
            return ret;
        }
           /// <summary>
        /// get the max rel id in the collection.
        /// </summary>
        /// <returns></returns>
        public int GetMaxRelID()
        {
            int id = 0;
            foreach (Master master in InnerList)
            {
                int relID = PalFormatter.ParseInt(master.RelId.Substring(3));
                if (relID >id)
                {
                    id = relID;
                }
            }
            return id;
        }
        /// <summary>
        /// Is exist master rel id in the collection.
        /// </summary>
        /// <param name="relID"></param>
        /// <returns></returns>
        public bool IsExistRelId(string relID)
        {
            Master ret = null;
            if (relID != null && relID != ShareConst.Empty)
            {
                foreach (Master master in InnerList)
                {
                    if (master.RelId == relID)
                    {
                        ret = master;
                        break;
                    }
                }
            }

            if (ret != null)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Is exist master in the collection.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsExist(string name)
        {
            Master ret = null;
            if (name != null && name != ShareConst.Empty)
            {
                foreach (Master master in InnerList)
                {
                    if ((master.Name == name)
                        || (master.NameU == name))
                    {
                        ret = master;
                        break;
                    }
                }
            }
            
            if(ret != null)
                return true;
            else
                return false;
        }
        #region Internal Class

        internal class MasterCollectionNode : Node
        {
            #region Private fields
            private MasterCollection m_obj;
            #endregion

            #region Public Constructors
            internal MasterCollectionNode(MasterCollection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal MasterCollectionNode(MasterCollection obj)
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
        private Diagram GetDiagram()
        {
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent;
            return (Diagram)diagramNode.Obj;
        }
	}
}
