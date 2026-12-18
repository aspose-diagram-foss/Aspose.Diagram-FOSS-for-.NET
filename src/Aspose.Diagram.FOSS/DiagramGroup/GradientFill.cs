using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

    /// <summary>
    /// Represents the gradient fill.
    /// </summary>
    public class GradientFill
    {

        private GradientStopCollection m_GradientStops;
        private IntValue m_GradientDir= new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private DoubleValue m_GradientAngle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private BoolValue m_GradientEnabled = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private Node m_Node;
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.FillConst.FillGradient; }
        }

        internal GradientFill(Node parent)
        {
            m_Node = new GradientFillNode(this, parent);
            m_GradientStops = new GradientStopCollection(Node);   
        }
        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return
                       m_GradientDir.IsDefault &&
                       m_GradientAngle.IsDefault &&
                       m_GradientEnabled.IsDefault;
                       
            }
        }

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>

        internal object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        
        #endregion 
        
        /// <summary>
        /// Represents the gradient stop collection.
        /// </summary>
        public GradientStopCollection GradientStops
        {
            get
            {
                return this.m_GradientStops;
            }
        }

        /// <summary>
        /// Specifies the type of the fill color gradient
        /// </summary>
        public IntValue GradientDir
        {
            get
            {
                return this.m_GradientDir;
            }
            set
            {
                m_GradientDir = value;
            }
        }

        /// <summary>
        /// Specifies the orientation of the fill color gradient
        /// </summary>
        public DoubleValue GradientAngle
        {
            get
            {
                return this.m_GradientAngle;
            }
            set
            {
                m_GradientAngle = value;
            }
        }
        
        /// <summary>
        /// Specifies whether the fill color gradient is visible.
        /// </summary>
        public BoolValue GradientEnabled
        {
            get
            {
                return this.m_GradientEnabled;
            }
            set
            {
                m_GradientEnabled = value;
            }
        }

        internal class GradientFillNode : Node
        {
            #region Private fields
            private GradientFill m_obj;
            #endregion

            #region Public Constructors
            internal GradientFillNode(GradientFill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GradientFillNode(GradientFill obj)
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
    }



}
