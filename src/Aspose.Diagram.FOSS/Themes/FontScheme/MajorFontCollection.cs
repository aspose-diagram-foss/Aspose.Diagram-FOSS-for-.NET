namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Defines a major font which is used in the font scheme.
    /// </summary>
    internal class MajorFontCollection : TextFontCollection
    {
        internal MajorFontCollection(Node parent):base(parent){}

        internal override string NodeName
        {
            get { return VsdxConst.Themes.MajorFont; }
        }
    }
}
