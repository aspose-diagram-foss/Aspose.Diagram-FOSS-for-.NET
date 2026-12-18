using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Contains information about a font.
	/// </summary>
	public class Font
	{

		#region Private fields

        private int m_ID = ShareConst.IntDefault;
        private string m_Name = null;
        private string m_UnicodeRanges = ShareConst.Empty;
        private string m_CharSets = ShareConst.Empty;
        private string m_Panos = ShareConst.Empty;
        private int m_Flags = ShareConst.IntDefault;
        private Node m_Node;

		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public Font() : this(null)
		{
		}

        internal Font(Node parent)
        {
            m_Node = new FontNode(this, parent);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DiagramConst.FaceName; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ID == ShareConst.IntDefault &&
                       m_Name == null &&
                       m_UnicodeRanges == ShareConst.Empty &&
                       m_CharSets == ShareConst.Empty &&
                       m_Panos == ShareConst.Empty &&
                       m_Flags == ShareConst.IntDefault;
            }
        }

        /// <summary>
        /// The ID of the element within its parent element.
        /// </summary>
        public int ID
        {
          get { return m_ID; }
          set { m_ID = value; }
        }

        /// <summary>
        /// The name of the font as a UTF-16 Unicode string.
        /// </summary>
        public string Name
        {
          get { return m_Name; }
          set { m_Name = value; }
        }

        /// <summary>
        /// The supported Unicode ranges of the font.
        /// </summary>
        public string UnicodeRanges
        {
          get { return m_UnicodeRanges; }
          set { m_UnicodeRanges = value; }
        }

        /// <summary>
        /// The supported character sets of the font.
        /// </summary>
        public string CharSets
        {
          get { return m_CharSets; }
          set { m_CharSets = value; }
        }

        /// <summary>
        /// The panose signature for the font. Panose is a classification system for typefaces that categorizes them based upon their visual characteristics.
        /// </summary>
        public string Panos
        {
          get { return m_Panos; }
          set { m_Panos = value; }
        }

        /// <summary>
        /// Flags that indicate the following: missing font, default font, asian font, complex font, vertical font, and font type.
        /// </summary>
        public int Flags
        {
          get { return m_Flags; }
          set { m_Flags = value; }
        }

		#endregion

        #region Internal Class

        internal class FontNode : Node
        {
            #region Private fields
            private Font m_obj;
            #endregion

            #region Public Constructors
            internal FontNode(Font obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontNode(Font obj)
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
