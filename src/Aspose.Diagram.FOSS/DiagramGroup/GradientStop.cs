using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
    /// <summary>
    /// Represents the gradient stop.
    /// </summary>
    public class GradientStop 
    {
        private GradientStopCollection m_stops;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        public GradientStop() :this(null)
        {
        }
        internal GradientStop(Node parent)
        {
            m_Node = new GradientStopNode(this, parent);
        }
        
        private DoubleValue m_Position = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.FillConst.FillGradient; }
        }
        /// <summary>
        /// The position of the stop.
        /// </summary>
        public DoubleValue Position
        {
            get { return m_Position; }
            set { m_Position = value; }
        }
        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        internal int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return
                       m_IX == ShareConst.IntDefault &&
                       m_Position.IsDefault &&
                       m_color.IsDefault &&
                       m_Trans.IsDefault;

            }
        }
        /// <summary>
        /// Gets the color of this gradient stop.
        /// </summary>
        public ColorValue Color
        {
            get
            {
                return this.m_color;
            }
            set
            {
                m_color = value;
            }
        }

        internal ColorValue m_color = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);

      
        
        /// <summary>
        /// Returns or sets the degree of transparency of the area as a value from 0.0 (opaque) through 1.0 (clear).
        /// </summary>
        public DoubleValue Transparency
        {
            get { return m_Trans; }
            set { m_Trans = value; }
        }
        private DoubleValue m_Trans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);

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
        internal class GradientStopNode : Node
        {
            #region Private fields
            private GradientStop m_obj;
            #endregion

            #region Public Constructors
            internal GradientStopNode(GradientStop obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GradientStopNode(GradientStop obj)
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
    }
}
