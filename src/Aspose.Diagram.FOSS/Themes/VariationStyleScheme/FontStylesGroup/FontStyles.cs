namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// 
    /// </summary>
    internal class FontStyles : FontPropsCollection
    {
        #region Public Constructors 

        internal FontStyles(Node parent)
            : base(parent)
        {
        }

	    #endregion

        internal override string NodeName
        {
            get { return VsdxConst.Themes.FontStyles; }
        }
    }
}
