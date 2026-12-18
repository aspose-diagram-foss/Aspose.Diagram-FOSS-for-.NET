namespace Aspose.Diagram
{

    /// <summary>
    ///  Specifies the routing style and direction for all dynamic connectors on the drawing page that don't have a local routing style.
    /// </summary>
    public class RouteStyle
    {

        #region Private Fields

        private RouteStyleValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public RouteStyle(RouteStyleValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return m_Value == RouteStyleValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        ///  Specifies the routing style and direction for all dynamic connectors on the drawing page that don't have a local routing style.
        /// </summary>
        public RouteStyleValue Value
        {
            get { return m_Value; }
            set 
            { 
                m_Value = value;

                //DIAGRAMNET-50265
                this.m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
            }
        }
        /// <summary>
        /// Specifies attributes of an element.
        /// </summary>
        public UnitFormulaErr Ufe
        {
            get { return m_Ufe; }

        }

        #endregion

        #region Public Methods
        /// <summary>
        /// Are objects equal.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public override bool Equals(object value)
        {
            bool ret = false;
            if (value is RouteStyle)
            {
                RouteStyle obj = (RouteStyle)value;
                ret = (m_Value == obj.Value) && (m_Ufe.Equals(obj.Ufe));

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
        #endregion
    } 
}
