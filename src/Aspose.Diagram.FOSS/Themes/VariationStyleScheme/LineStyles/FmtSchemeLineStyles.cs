namespace Aspose.Diagram.Themes
{
    internal class FmtSchemeLineStyles : LineStyleCollection
    {
        #region Public Constructors 

        internal FmtSchemeLineStyles(Node parent)
            :base(parent)
        {
        }

	    #endregion

        internal override string NodeName
        {
            get { return VsdxConst.Themes.FmtSchemeLineStyles; }
        }
    }
}
