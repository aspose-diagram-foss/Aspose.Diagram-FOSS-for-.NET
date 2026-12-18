namespace Aspose.Diagram.OpenXML
{
    internal class DataImpObject
    {
        internal string Name = null;
        internal string ShapeId = null;
        internal string ImpEntryName = null;
        internal string ImageTarget = null;

        internal bool Alternate = false;
        internal DataImpObject(bool alternate)
        {
            this.Alternate = alternate;

        }
    }
}
