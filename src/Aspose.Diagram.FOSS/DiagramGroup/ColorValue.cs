using System;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Rendering;

namespace Aspose.Diagram
{

    /// <summary>
    /// Represents color value
    /// </summary>
    public class ColorValue : ICloneable
    {
        #region Private Fields
        private string m_Value;
        private UnitFormulaErr m_Ufe;
        #endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="unit"></param>
        public ColorValue(string value, MeasureConst unit)
        {
            m_Value = value;
            m_Ufe = new UnitFormulaErr(unit, ShareConst.Empty, ShareConst.Empty);
        }
        #endregion

        #region Public Properties
        internal bool IsDefault
        {
            get { return m_Value == ShareConst.Empty && m_Ufe.IsDefault; }
        }
        internal bool IsThemed
        {
            get { return m_Value == VsdxConst.Themed || m_Ufe.F == "THEMEVAL()"; }
        }
        /// <summary>
        /// Color Value. To set the color, enter a number from 0 to 23 or the RGB value in hexadecimal notation.
        /// </summary>
        public string Value
        {
            get { return m_Value; }
            set 
            {
                if (value.StartsWith("RGB"))
                {
                    m_Value = StyleHelper.GetHexColorFromRGB(value);
                }
                else
                {
                    m_Value = value;
                }
            }
        }

        /// <summary>
        /// Attributes of an element.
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
            if (value is ColorValue)
            {
                ColorValue colorValue = (ColorValue)value;
                ret = (m_Value == colorValue.m_Value) && (m_Ufe.Equals(colorValue.m_Ufe));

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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            (copy as ColorValue).Value = new string(this.Value.ToCharArray());
            return copy;
        }

        #endregion

    }
}
