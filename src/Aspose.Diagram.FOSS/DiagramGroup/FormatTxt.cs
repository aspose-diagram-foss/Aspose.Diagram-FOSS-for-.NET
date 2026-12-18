namespace Aspose.Diagram
{
    /// <summary>
    /// Abstract class for formatting of text
    /// </summary>
    public abstract class FormatTxt
    {
        #region Public Properties
        /// <summary>
        /// Value
        /// </summary>
        public abstract string Value
        {
            get;
        }
        #endregion

        #region Protected Properties

        /// <summary>
        /// Replace chars &amp; &lt; &gt; with correct ones
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected internal string ReplaceTechChars(string value)
        {
            if (value == null)
            {
                return "";
            }
            value = value.Replace("&", "&amp;");
            value = value.Replace("<", "&lt;");
            value = value.Replace(">", "&gt;");
            return value;
        }
        #endregion

        #region Internal methods


        #endregion

    }




  
}
