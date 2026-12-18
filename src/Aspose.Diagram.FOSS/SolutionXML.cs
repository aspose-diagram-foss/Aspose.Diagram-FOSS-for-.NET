using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
    /// <summary>
    /// Contains solution-specific, well-formed XML data that is prefixed in an explicit namespace and is stored with a document.
    /// </summary>
    public class SolutionXML : ICloneable
    {
        #region Private Fields
        private string m_Name = "";
        private string m_XmlValue = "";
        private Node m_Node;
        private string m_relId = null;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="xmlValue"></param>
        public SolutionXML(string name, string xmlValue)
        {
            m_Name = name;
            m_XmlValue = xmlValue;
            
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        public SolutionXML()
        {
            m_Node = new SolutionXMLNode(this, null);
        }

        internal SolutionXML(Node parent)
        {
            m_Node = new SolutionXMLNode(this, parent);
        }
        #endregion

        #region Public Properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            //get { return DGConst.SolutionXML; }
            get { return DGConst.Solution; }
        }
        internal string RelId
        {
            get { return m_relId; }
            set { m_relId = value; }
        }
        /// <summary>
        /// A unique name to identify the XML data set.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        private Diagram GetDiagram()
        {
            if (this.Node == null || this.Node.Parent == null || Node.Parent.Parent == null)
            {
                return null;
            }
            Diagram.DiagramNode diagramNode =
               (Diagram.DiagramNode)this.Node.Parent.Parent; 
            return (Diagram)diagramNode.Obj;
        }
        internal int Index
        {
            get
            {
                Diagram dia = GetDiagram();
                if (dia == null)
                {
                    return 0;
                }
                else
                {
                    for (int i = 0; i < dia.SolutionXMLs.Count; i++)
                    {
                        SolutionXML solution = dia.SolutionXMLs[i];
                        if (solution == this)
                            return i;
                    }
                    return -1;
                }
            }
        }
      
        /// <summary>
        /// Contains solution-specific, well-formed XML data that is prefixed in an explicit namespace and is stored with a document.
        /// </summary>
        public string XmlValue
        {
            get { return m_XmlValue; }
            set { m_XmlValue = value; }
        }

        internal bool IsDefault
        {
            get { return m_Name == ShareConst.Empty && m_XmlValue == ShareConst.Empty; }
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

        internal class SolutionXMLNode : Node
        {
            #region Private fields
            private SolutionXML m_obj;
            #endregion

            #region Public Constructors
            internal SolutionXMLNode(SolutionXML obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal SolutionXMLNode(SolutionXML obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.Name);
            }
            #endregion
        }
    }
}
