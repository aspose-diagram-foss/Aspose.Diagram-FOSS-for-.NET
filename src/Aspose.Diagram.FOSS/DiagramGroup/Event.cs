using System;
using Aspose.Diagram.Manipulation;


namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that specify formulas that control shape events.
	/// </summary>
    public class Event: ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_TheData = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_TheText = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_EventDblClick = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_EventXFMod = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_EventDrop = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
	    private DoubleValue m_EventMultiDrop = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Event(Node parent)
        {
            m_Node = new EventNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.EventConst.Event; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_TheData.IsDefault &&
                       m_TheText.IsDefault &&
                       m_EventDblClick.IsDefault &&
                       m_EventXFMod.IsDefault &&
                       m_EventDrop.IsDefault &&
                       m_EventDrop.IsDefault;
            }
        }
        //internal ArrayList FormulaConnectors = null;
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    /// Reserved for future use.
	    /// </summary>
        public DoubleValue TheData
	    {
	        get { return m_TheData; }
            set { m_TheData = value; }
	    }

	    /// <summary>
	    /// An event element that is evaluated when a shape's text or text composition changes.
	    /// </summary>
	    public DoubleValue TheText
	    {
	        get { return m_TheText; }
            set { m_TheText = value; }
	    }

	    /// <summary>
	    /// An event element that is evaluated when a shape is double-clicked.
	    /// </summary>
	    public DoubleValue EventDblClick
	    {
	        get { return m_EventDblClick; }
            set { m_EventDblClick = value; }
	    }

	    /// <summary>
	    /// An event element that is evaluated when a shape's position or orientation on the page is transformed.
	    /// </summary>
	    public DoubleValue EventXFMod
	    {
	        get { return m_EventXFMod; }
            set { m_EventXFMod = value; }
	    }

	    /// <summary>
	    /// An event element that is evaluated when a shape is dropped on the drawing page, either as an instance or when a shape is duplicated or pasted.
	    /// </summary>
	    public DoubleValue EventDrop
	    {
	        get { return m_EventDrop; }
            set { m_EventDrop = value; }
	    }
        /// <summary>
        /// EventMultiDrop.
        /// </summary>
	    public DoubleValue EventMultiDrop
	    {
	        get { return m_EventMultiDrop; }
            set { m_EventMultiDrop = value; }
	    }

        #endregion

        

        #region Internal Class

        internal class EventNode : Node
        {
            #region Private fields
            private Event m_obj;
            #endregion

            #region Public Constructors
            internal EventNode(Event obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EventNode(Event obj)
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


        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
