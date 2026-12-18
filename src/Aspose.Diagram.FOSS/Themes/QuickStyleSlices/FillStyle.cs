namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a theme scheme fill.
    /// there are 6 subclass, (ISO/IEC29500: 2008)
    /// blipFill (Picture Fill)	§20.1.8.14
    /// gradFill(Gradient Fill)    §20.1.8.33
    /// grpFill(Group Fill)    §20.1.8.35
    /// noFill(No Fill)    §20.1.8.44
    /// pattFill(Pattern Fill) §20.1.8.47
    /// solidFill(Solid Fill)  §20.1.8.54
    /// </summary>
    internal abstract class FillStyle
    {
        #region Private fields

        private int m_IX;
        #endregion Private fields

        #region Public properties
        
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        #endregion Public properties

        #region Internal properties

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return false;
            }
        }

        abstract internal Node Node { get; }


        abstract internal string NodeName { get; }


        #endregion
    }
}
