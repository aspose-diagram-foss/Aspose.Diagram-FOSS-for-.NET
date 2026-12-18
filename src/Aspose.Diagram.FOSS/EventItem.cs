using System;


namespace Aspose.Diagram
{
	/// <summary>
    /// Encapsulates an event code. An EventItem element can trigger two kinds of actions: it can run an add-on, or it can send a notification of the event to the calling program.
	/// </summary>
	public class  EventItem
	{
		#region Private fields
        private int m_Id = ShareConst.IntDefault;
        private int m_Action = ShareConst.IntDefault;
        private int m_EventCode = ShareConst.IntDefault;
        private string m_Target = ShareConst.Empty;
        private string m_TargetArgs = null;//Empty is not default for it element
        private BOOL m_Enabled = ShareConst.BoolDefault;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal EventItem(Node parent)
		{
            m_Node = new EventItemNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public EventItem()
        {
            m_Node = new Node(EventItemConst.EventItem);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return EventItemConst.EventItem; }
        }
        

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.IntDefault &&
                       m_Action == ShareConst.IntDefault &&
                       m_EventCode == ShareConst.IntDefault &&
                       m_Target == ShareConst.Empty &&
                       m_TargetArgs == null &&
                       m_Enabled == ShareConst.BoolDefault;
            }
        }

	    /// <summary>
	    /// The ID of the event.
	    /// </summary>
	    public int ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }

	    /// <summary>
	    /// Specifies the action code of the parent EventItem element.For an EventItem element to be saved in a DatadiagramML file, it must be persistable. Currently, the only valid action code a persistable event can have is 1 (ONEVENT_ACT_RUNADDON).
	    /// </summary>
	    public int Action
	    {
	        get { return m_Action; }
	        set { m_Action = value; }
	    }

	    /// <summary>
	    /// A code indicating the event that triggers the add-on. For more information on event codes, see Event Codes in the Microsoft Visio 2007 Automation Reference.
	    /// </summary>
	    public int EventCode
	    {
	        get { return m_EventCode; }
	        set { m_EventCode = value; }
	    }

	    /// <summary>
	    /// Specifies the target of an event.
	    /// </summary>
	    public string Target
	    {
	        get { return m_Target; }
	        set { m_Target = value; }
	    }

	    /// <summary>
	    /// Specifies a string containing arguments to be sent to the target of an event.
	    /// </summary>
	    public string TargetArgs
	    {
	        get { return m_TargetArgs; }
	        set { m_TargetArgs = value; }
	    }

	    /// <summary>
	    /// Represents a flag indicating if the event is enabled or disabled.
	    /// </summary>
        public BOOL Enabled
	    {
	        get { return m_Enabled; }
	        set { m_Enabled = value; }
	    }

	    #endregion


        #region Internal Class

        internal class EventItemNode : Node
        {
            #region Private fields
            private EventItem m_obj;
            #endregion

            #region Public Constructors
            internal EventItemNode(EventItem obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EventItemNode(EventItem obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
            }
            #endregion
        }
        #endregion
    }
}
