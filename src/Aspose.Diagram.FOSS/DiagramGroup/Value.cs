using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
    /// <summary>
    /// Value.
    /// </summary>
    public class Value : ICloneable
    {
        #region Private Fields
        private UnitFormulaErrV m_Ufev;
        private string m_Val = ShareConst.Empty;
        
        #endregion

        private Node m_Node;
        private string m_NodeName;
        private SolutionXML m_SolutionXML = new SolutionXML();

        #region Constructors
        internal Value(string nodename)
            : this(nodename, null)
        {       
        }

        internal Value(string nodename, Node parent)
        {
            m_Ufev = new UnitFormulaErrV(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty, ShareConst.Empty);
            m_NodeName = nodename;
            m_Node = new ValueNode(this , parent);
        }

        #endregion

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return m_NodeName; }
        }

        internal bool IsDefault
        {
            get { return m_Ufev.IsDefault && m_Val == ShareConst.Empty; }
        }
        /// <summary>
        /// Specified attributes of an element.
        /// </summary>
        public UnitFormulaErrV Ufev
        {
            get { return m_Ufev; }
            set { m_Ufev = value; }
        }
        /// <summary>
        /// Text value
        /// </summary>
        public string Val
        {
            get { return m_Val; }
            set { m_Val = value; }
        }

        /// <summary>
        /// Contains solution-specific, well-formed XML data that is prefixed in an explicit namespace and is stored with a document.
        /// </summary>
        public SolutionXML SolutionXML
        {
            get { return m_SolutionXML; }
            set { m_SolutionXML = value; }
        }

        /// <summary>
        /// Are objects equal.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            bool ret = false;
            if (obj is Value)
            {
                Value value = (Value)obj;
                ret = (m_Ufev.Equals(value.m_Ufev) && m_Val == value.Val);

            }
            return ret;
        }
        /// <summary>
        /// Serves as a hash function for a particular type.
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        #region Internal Class

        internal class ValueNode : Node
        {
            #region Private fields
            private Value m_obj;
            #endregion

            #region Public Constructors
            internal ValueNode(Value obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ValueNode(Value obj)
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
