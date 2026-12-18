namespace Aspose.Diagram
{


    /// <summary>
    /// Specifies whether a placeable shape moves away when you drag another placeable shape near the shape on the drawing page.
    /// </summary>
    public class ShapePlowCode
    {

        #region Private Fields

        private ShapePlowCodeValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public ShapePlowCode(ShapePlowCodeValue value)
        {
            Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties

        internal bool IsDefault
        {
            get { return Value == ShapePlowCodeValue.Undefined && Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies whether a placeable shape moves away when you drag another placeable shape near the shape on the drawing page.
        /// </summary>
        public ShapePlowCodeValue Value
        {
            get { return m_Value; }
            set { m_Value = value; }
        }
        /// <summary>
        /// Specifies attributes of an element.
        /// </summary>
        public UnitFormulaErr Ufe
        {
            get { return m_Ufe; }
            set { m_Ufe = value; }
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
            if (value is ShapePlowCode)
            {
                ShapePlowCode obj = (ShapePlowCode)value;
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
