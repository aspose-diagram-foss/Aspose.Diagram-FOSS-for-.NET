using System;
using System.Drawing;


namespace Aspose.Diagram
{
    /// <summary>
    /// Contains a color table entry. Each color table entry specifies a standard color that is available for application to objects such as shapes, text, and layers in the document.
    /// </summary>
    public class ColorEntry
    {
        #region Private fields
        private Node m_Node;
        private Color m_Color = Color.Empty;
        private int m_IX = ShareConst.IntDefault;
        #endregion

        #region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public ColorEntry() : this(null)
        {
        }
        internal ColorEntry(Node parent)
        {
            m_Node = new ColorEntryNode(this, parent);
        }
		#endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.ColorEntry; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return Color == Color.Empty &&
                       IX == ShareConst.IntDefault;
            }
        }
        /// <summary>
        /// Required int. The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        /// <summary>
        /// Represents an ARGB color.
        /// </summary>
        public Color Color
        {
            get { return m_Color; }
            set { m_Color = value; }
        }

        #endregion

        #region Internal Class

        internal class ColorEntryNode : Node
        {
            #region Private fields
            private ColorEntry m_obj;
            #endregion

            #region Public Constructors
            internal ColorEntryNode(ColorEntry obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ColorEntryNode(ColorEntry obj)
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
