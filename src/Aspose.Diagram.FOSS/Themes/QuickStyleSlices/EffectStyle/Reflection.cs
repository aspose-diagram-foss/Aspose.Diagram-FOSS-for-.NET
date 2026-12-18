using System.Drawing;

namespace Aspose.Diagram.Themes
{
    class Reflection
    {
        #region Private fields
        private Node m_Node;
        private SchemeColor m_schemeClr;
        private Color m_rgbClr;
        private int m_alpha;

        internal int m_Direction;
        internal int m_Distance;
        // in unit of EMUs
        internal int m_BlurRadius;
        internal bool m_RotWithShape = true;

        private int m_kx, m_ky;
        private double m_sx, m_sy;

        private double m_stA;
        private double m_stPos;
        private double m_endA;
        private double m_endPos;
        private int m_fadeDir;
        #endregion Private fields

        #region Public Constructors
        public Reflection(Node parent)
        {
            m_Node = new ReflectionNode(this, parent);
            m_schemeClr = new SchemeColor(Node);
        }
        #endregion Public Constructors

        #region Public properties
        public SchemeColor SchemeColor
        {
            get { return m_schemeClr; }
            set { m_schemeClr = value; }
        }
        public Color RgbClr
        {
            get { return m_rgbClr; }
            set { m_rgbClr = value; }
        }
        public int Alpha
        {
            get { return m_alpha; }
            set { m_alpha = value; }
        }
        /// <summary>
        /// Gets and sets how far to offset the shadow, in unit of pt.
        /// </summary>
        public double Distance
        {
            get { return UnitHelper.EmuToPt(m_Distance); }
            set { m_Distance = UnitHelper.PtToEmu(value); }
        }

        /// <summary>
        /// Gets and sets the blur radius, in unit of points.
        /// </summary>
        public double Blur
        {
            get { return UnitHelper.EmuToPt(m_BlurRadius); }
            set { m_BlurRadius = UnitHelper.PtToEmu(value); }
        }

        /// <summary>
        /// Gets and sets the direction to offset the shadow.
        /// </summary>
        public double Dir
        {
            get { return UnitHelper.From60000ths(m_Direction); }
            set { m_Direction = UnitHelper.To60000ths(value); }

        }

        /// <summary>
        /// Gets and sets whether the shadow should rotate with the shape if the shape is rotated. 
        /// </summary>
        internal bool RotWithShape
        {
            get { return m_RotWithShape; }
            set { m_RotWithShape = value; }
        }

        internal double Kx
        {
            get { return UnitHelper.From60000ths(m_kx); }
            set { m_kx = UnitHelper.To60000ths(value); }
        }
        internal double Ky
        {
            get { return UnitHelper.From60000ths(m_ky); }
            set { m_ky = UnitHelper.To60000ths(value); }
        }
        internal double Sx
        {
            get { return m_sx; }
            set { m_sx = value; }
        }
        internal double Sy
        {
            get { return m_sy; }
            set { m_sy = value; }
        }

        internal double StA
        {
            get { return m_stA; }
            set { m_stA = value; }
        }
        internal double StPos
        {
            get { return m_stPos; }
            set { m_stPos = value; }
        }
        internal double EndA
        {
            get { return m_endA; }
            set { m_endA = value; }
        }
        internal double EndPos
        {
            get { return m_endPos; }
            set { m_endPos = value; }
        }
        internal int FadeDir
        {
            get { return m_fadeDir; }
            set { m_fadeDir = value; }
        }
        #endregion Public properties

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return false;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.Reflection; }
        }

        internal class ReflectionNode : Node
        {
            #region Private fields
            private Reflection m_obj;
            #endregion

            #region Public Constructors
            internal ReflectionNode(Reflection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ReflectionNode(Reflection obj)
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
            //protected override string GetPath()
            //{
            //    return base.GetPath() + String.Format(ShareConst.Index, m_obj.IX);
            //}
            #endregion
        }
        #endregion
    }
}
