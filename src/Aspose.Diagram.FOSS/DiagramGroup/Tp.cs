using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{

    /// <summary>
    /// Specifies the beginning of a tabs properties run. The run is defined to the end of the text or until the next 
    /// </summary>
    public class Tp : FormatTxt
    {
        #region Private Fields
        private int m_IX;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="IX">The zero-based index of the element within its parent element.</param>
        public Tp(int IX)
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
                //return String.Format(DGConst.TextConst.tpix, m_IX);
                return DGConst.TextConst.tpix + PalFormatter.IntToStr(m_IX) + DGConst.TextConst.ixend;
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
