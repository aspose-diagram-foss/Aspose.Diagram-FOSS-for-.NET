namespace Aspose.Diagram
{
    /// <summary>
    /// This interface is used for unit test to create Mock object of Page.
    /// </summary>
    internal interface IPage
    {
        Page AssociatedPage { get; set; }
        BOOL Background { get; set; }
        Page BackPage { get; set; }
        ConnectCollection Connects { get; }
        int ID { get; set; }
        string Name { get; set; }
        string NameU { get; set; }
        PageSheet PageSheet { get; }
        int ReviewerID { get; set; }
        ShapeCollection Shapes { get; }
        double ViewCenterX { get; set; }
        double ViewCenterY { get; set; }
        double ViewScale { get; set; }
    }
}
