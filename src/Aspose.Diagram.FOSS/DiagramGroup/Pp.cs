using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{
    /// <summary>
    /// Specifies the beginning of a paragraph properties run. The run is defined to the end of the text or until the next 
    /// </summary>
    public class Pp : FormatTxt
    {
        #region Private Fields
        private int m_IX;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="IX">The index of the Para element that specifies the formatting applied to this run.</param>
        public Pp(int IX)
        {
            m_IX = IX;
        }
        #endregion

        #region Public Properties

        /// <summary>
        /// Value
        /// </summary>
        public override string Value
        {
            get
            {
                //return String.Format(DGConst.TextConst.ppix, m_IX);
                return DGConst.TextConst.ppix + PalFormatter.IntToStr(m_IX) + DGConst.TextConst.ixend;
            }

        }
        #endregion

        #region Internal methods

        internal int IX
        {
            get
            {
                return m_IX;
            }
        }
        #endregion
    }
}
