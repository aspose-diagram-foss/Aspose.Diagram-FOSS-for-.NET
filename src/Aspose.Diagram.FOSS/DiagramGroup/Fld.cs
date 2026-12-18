using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{
    /// <summary>
    /// Indicates a text-field insertion point for the corresponding Field element.
    /// </summary>
    public class Fld : FormatTxt
    {
        #region Private Fields
        private int m_IX;
        private Shape m_shape;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="IX">The zero-based index of the element Field within its parent element Shape.</param>
        /// <param name="shape">Shape.</param>
        public Fld(int IX, Shape shape)
        {
            m_IX = IX;
            m_shape = shape;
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
                string ret = "";
                if (m_IX < m_shape.Fields.Count)
                {
                    Field f = m_shape.Fields[m_IX];
                    string val = ReplaceTechChars(f.Value.Val);
                    //ret = String.Format(DGConst.TextConst.fldix, field.IX, val);
                    ret = DGConst.TextConst.fldix + PalFormatter.IntToStr(m_IX) + DGConst.TextConst.fldixend +val+ DGConst.TextConst.fldend;
                }
                else if(m_shape.MasterShape != null) //net51443
                {
                    if (m_shape.Fields.Count == 0 && m_IX < m_shape.MasterShape.Fields.Count)
                    {
                        Field f = m_shape.MasterShape.Fields[m_IX];
                        string val = ReplaceTechChars(f.Value.Val);
                        //ret = String.Format(DGConst.TextConst.fldix, field.IX, val);
                        ret = DGConst.TextConst.fldix + PalFormatter.IntToStr(m_IX) + DGConst.TextConst.fldixend + val + DGConst.TextConst.fldend;
                    }
                }
                return ret;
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
