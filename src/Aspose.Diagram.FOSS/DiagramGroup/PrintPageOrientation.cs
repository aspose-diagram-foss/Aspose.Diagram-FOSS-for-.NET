using System;
namespace Aspose.Diagram
{

    /// <summary>
    /// Determines whether the page is printed in portrait or landscape orientation.
    /// </summary>
    public class PrintPageOrientation : ICloneable
    {

        #region Private Fields

        private PrintPageOrientationValue m_Value;
        private PrintProps m_pp;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        public PrintPageOrientation(PrintProps pp,PrintPageOrientationValue value)
        {
            m_pp = pp;
            m_Value = value;
            m_Ufe = new UnitFormulaErr(MeasureConst.Undefined, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == PrintPageOrientationValue.Undefined && m_Ufe.IsDefault; }
        }
        internal void setPrintPageOrientationValue(PrintPageOrientationValue value)
        {
            m_Value = value;
        }
        /// <summary>
        /// Determines whether the page is printed in portrait or landscape orientation.
        /// </summary>
        public PrintPageOrientationValue Value
        {
            get { return m_Value; }
            set 
            { 
                m_Value = value;
                if(this.m_pp.Node.Parent != null && this.m_pp.Node.Parent is PageSheet.PageSheetNode)
                {
                    PageSheet ps = (PageSheet)((PageSheet.PageSheetNode)(this.m_pp.Node.Parent)).Obj;
                    double psWidth = ps.PageProps.PageWidth.Value;
                    double psHeight = ps.PageProps.PageHeight.Value;
                    if ((m_Value == PrintPageOrientationValue.Landscape && psHeight> psWidth)
                        || (m_Value == PrintPageOrientationValue.Portrait && psHeight< psWidth))
                    {         
                        ps.PageProps.PageWidth.Value = psHeight;
                        ps.PageProps.PageHeight.Value = psWidth;
                    }
                    
                }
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
            if (value is PrintPageOrientation)
            {
                PrintPageOrientation obj = (PrintPageOrientation)value;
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
        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            PrintPageOrientation copy = new PrintPageOrientation(this.m_pp, this.m_Value);
            copy.m_Ufe = (UnitFormulaErr)this.m_Ufe.Clone();
            return copy;
        }

        #endregion

    }
}
