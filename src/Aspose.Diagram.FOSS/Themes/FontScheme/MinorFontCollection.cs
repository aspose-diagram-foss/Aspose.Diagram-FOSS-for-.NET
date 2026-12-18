namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Defines a minor font which is used in the font scheme.
    /// </summary>
    internal class MinorFontCollection : TextFontCollection
    {
        internal MinorFontCollection(Node parent) : base(parent) { }

        internal override string NodeName
        {
            get { return VsdxConst.Themes.MinorFont; }
        }
    }
}
