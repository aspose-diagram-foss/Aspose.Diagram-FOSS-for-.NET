namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies how placeable shapes flip and/or rotate on a page when shapes are laid out using the Lay Out Shapes command in Microsoft Visio. The following hexadecimal values are allowed.
    /// </summary>
    public class PlaceFlip
    {

        #region Private Fields

        private PlaceFlipValue m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public PlaceFlip(PlaceFlipValue value)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == PlaceFlipValue.Undefined && m_Ufe.IsDefault; }
        }
        /// <summary>
        /// Specifies how placeable shapes flip and/or rotate on a page when shapes are laid out using the Lay Out Shapes command in Microsoft Visio. The following hexadecimal values are allowed.
        /// </summary>
        public PlaceFlipValue Value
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
            if (value is PlaceFlip)
            {
                PlaceFlip obj = (PlaceFlip)value;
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
