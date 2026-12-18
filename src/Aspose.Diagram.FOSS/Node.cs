namespace Aspose.Diagram
{

	/// <summary>
	/// It is base class for all nodes in object model
	/// </summary>
	internal class Node
	{
		#region Private fields
        private Node m_parent;
        private string m_nodename = ShareConst.Empty;
        
		#endregion

		#region Public Constructors 
        public Node(string nodename, Node parent)
		{
            m_parent = parent;
            m_nodename = nodename;
		}

        public Node(string nodename)
        {
            m_nodename = nodename;
        }
		#endregion

		#region Public properties

        internal string Path 
        {
            get
            {
                return GetInternalPath();
            }
        }

        internal Node Parent
        {
            get { return m_parent; }
            set { m_parent = value; }
        }

        internal string NodeName
        {
            get { return m_nodename; }
        }

	    internal virtual bool IsDefault
	    {
	        get { return true; }
	    }

		#endregion

		#region Protected methods
        protected virtual string GetInternalPath()
        {
            if(m_parent == null)
                return ShareConst.Slesh + NodeName;
            else
                return m_parent.Path + ShareConst.Slesh + NodeName;
        }
		#endregion

    }
}
