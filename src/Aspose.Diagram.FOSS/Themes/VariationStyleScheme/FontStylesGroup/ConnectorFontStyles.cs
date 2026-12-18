namespace Aspose.Diagram.Themes
{
    internal class ConnectorFontStyles : FontPropsCollection
    {
        #region Public Constructors 

        internal ConnectorFontStyles(Node parent)
            :base(parent)
        {
        }

	    #endregion

        internal override string NodeName
        {
            get { return VsdxConst.Themes.ConnectorFontStyles; }
        }
    }
}
