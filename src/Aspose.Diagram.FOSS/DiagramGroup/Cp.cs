using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{

    /// <summary>
    /// Marks the beginning of a character properties run that is formatted according to the corresponding Char element. The run is defined to the end of the text or until the next 
    /// </summary>
    public class Cp : FormatTxt
    {
        #region Private Fields
        private int m_IX;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="IX">The Char element index that this property run represents.</param>
        public Cp(int IX)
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
                //return String.Format(DGConst.TextConst.cpix, m_IX);
                return DGConst.TextConst.cpix + PalFormatter.IntToStr(m_IX) + DGConst.TextConst.ixend;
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
